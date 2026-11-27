using System;
using Assets._Scripts;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

public class FinalPromotionSequence : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private DialogueSystem npcDialogue;
    [SerializeField] private SituationData promotionDialogue;

    [Header("Conditions")]
    [Tooltip("Condition to set true once the promotion meeting finishes (e.g., IsDayComplete).")]
    [SerializeField] private ConditionTracker.ConditionEnum dayCompleteCondition;

    [Header("Cameras & Timing")]
    [SerializeField] private CinemachineCamera bossOfficeCamera;
    [SerializeField] private float standUpDelay = 1.0f;
    [SerializeField] private float fadeDuration = 1.0f;
    [Tooltip("Disable if your Day Complete UI/transition handles fading back in.")]
    [SerializeField] private bool fadeBackInAtEnd = true;

    private bool isSequenceRunning;
    private bool hasCompleted;
    private bool hasFinishedDialogue;

    private void OnEnable()
    {
        if (ConditionTracker.Instance != null)
        {
            ConditionTracker.Instance.OnConditionStateChanged += this.OnConditionStateChanged;
        }
    }

    private void OnDisable()
    {
        if (ConditionTracker.Instance != null)
        {
            ConditionTracker.Instance.OnConditionStateChanged -= this.OnConditionStateChanged;
        }
    }

    private void OnConditionStateChanged(ConditionTracker.ConditionState state)
    {
        if (state.Condition == ConditionTracker.ConditionEnum.FinalMeeting && state.ExpectedState)
        {
            this.StartPromotionSequence();
        }
    }

    public void StartPromotionSequence()
    {
        if (this.isSequenceRunning || this.hasCompleted) return;
        _ = this.RunPromotionSequenceAsync();
    }

    private void OnDialogueEnded()
    {
        this.hasFinishedDialogue = true;
    }

    private async Awaitable RunPromotionSequenceAsync()
    {
        this.isSequenceRunning = true;
        this.hasFinishedDialogue = false;

        try
        {
            Chair activeChair = Chair.ActiveChair;
            if (activeChair != null)
            {
                activeChair.StandUp();
            }

            GameManager.Instance.CurrentPlayerState = EnumPlayerState.Cutscene;

            if (activeChair != null)
            {
                await Awaitable.WaitForSecondsAsync(this.standUpDelay);
            }

            // Fade to black
            this.fadeCanvas.gameObject.SetActive(true);
            this.fadeCanvas.alpha = 0f;
            await this.fadeCanvas.DOFade(1f, this.fadeDuration).AsyncWaitForCompletion();

            // Swap to Boss Camera
            if (this.bossOfficeCamera != null)
                this.bossOfficeCamera.Priority = 100;

            CinemachineBrain cameraBrain = Camera.main.GetComponent<CinemachineBrain>();
            if (cameraBrain != null)
            {
                await Awaitable.WaitForSecondsAsync(0.1f);
                while (cameraBrain.IsBlending)
                {
                    await Awaitable.NextFrameAsync();
                }
            }

            // Fade in to Boss Office
            await this.fadeCanvas.DOFade(0f, this.fadeDuration).AsyncWaitForCompletion();
            this.fadeCanvas.gameObject.SetActive(false);

            // Run promotion dialogue
            GameManager.Instance.CurrentPlayerState = EnumPlayerState.Dialogue;

            if (this.promotionDialogue != null && this.npcDialogue != null)
            {
                this.npcDialogue.gameObject.SetActive(true);
                this.npcDialogue.OnDialogueEnded += this.OnDialogueEnded;
                this.npcDialogue.SetDialogue(this.promotionDialogue, false);
                this.npcDialogue.StartDialogue();
            }
            else
            {
                this.hasFinishedDialogue = true;
            }

            while (!this.hasFinishedDialogue)
            {
                await Awaitable.NextFrameAsync();
            }

            if (this.npcDialogue != null)
            {
                this.npcDialogue.OnDialogueEnded -= this.OnDialogueEnded;
                this.npcDialogue.gameObject.SetActive(false);
            }

            // TODO: Add extra promotion logic here later (SFX, trophy/badge reveal, etc.)

            // Fade out and reset camera
            GameManager.Instance.CurrentPlayerState = EnumPlayerState.Cutscene;
            this.fadeCanvas.gameObject.SetActive(true);
            await this.fadeCanvas.DOFade(1f, this.fadeDuration).AsyncWaitForCompletion();

            if (this.bossOfficeCamera != null)
                this.bossOfficeCamera.Priority = 0;

            if (cameraBrain != null)
            {
                await Awaitable.WaitForSecondsAsync(0.1f);
                while (cameraBrain.IsBlending)
                {
                    await Awaitable.NextFrameAsync();
                }
            }

            this.hasCompleted = true;

            if (ConditionTracker.Instance != null)
            {
                ConditionTracker.Instance.SetCondition(new ConditionTracker.ConditionState(ConditionTracker.ConditionEnum.FinalMeeting, false));
                ConditionTracker.Instance.SetCondition(new ConditionTracker.ConditionState(this.dayCompleteCondition, true));
            }

            if (this.fadeBackInAtEnd)
            {
                await this.fadeCanvas.DOFade(0f, this.fadeDuration).AsyncWaitForCompletion();
                this.fadeCanvas.gameObject.SetActive(false);
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"CRITICAL ERROR in FinalPromotionSequence: {e.Message}\n{e.StackTrace}");
        }
        finally
        {
            this.isSequenceRunning = false;
        }
    }
}