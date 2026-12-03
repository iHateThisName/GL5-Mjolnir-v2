using System;
using System.Collections.Generic;
using Assets._Scripts;
using UnityEngine;
using UnityEngine.Events;

public class NpcSituationStageController : MonoBehaviour
{
    public enum StageTrigger
    {
        OnSuccess,
        OnFailed,
        OnCompleted,
        OnActive
    }

    public enum NpcAnimAction
    {
        NoChange,
        Idle,
        Sitting,
        AtDesk
    }

    [Serializable]
    public class NpcStage
    {
        [Tooltip("Label for readability in the Inspector (e.g. 'After Phone Call').")]
        public string stageName;

        [Header("Trigger")]
        [Tooltip("The SituationData (phone call, email, or dialogue) that triggers this change.")]
        public SituationData triggerSituation;
        public StageTrigger triggerWhen = StageTrigger.OnSuccess;

        [Header("Transform (Optional)")]
        [Tooltip("Empty GameObject marking where the NPC should move and face. Leave empty to stay put.")]
        public Transform targetTransform;

        [Header("Animation (Optional)")]
        public NpcAnimAction animation = NpcAnimAction.NoChange;

        [Header("Dialogue (Optional)")]
        [Tooltip("Drag a DialogueAsset here to swap the NPC's dialogue. Leave empty to keep current.")]
        public SituationData newDialogue;
        public bool disableInteraction;

        [Header("Extra (Optional)")]
        [Tooltip("Optional extra actions (e.g. toggle a prop, enable/disable an object).")]
        public UnityEvent onStageApplied;

        [NonSerialized] public bool hasTriggered;
    }

    [Header("NPC References (Auto-filled if on the same GameObject)")]
    [SerializeField] private Transform npcToMove;
    [SerializeField] private NpcAnimationController animationController;
    [SerializeField] private DialogueSystem dialogueSystem;

    [Header("Workstation Chair (Optional)")]
    [Tooltip("Drag the coworker's Chair here. Marked occupied while sitting/at desk, freed on Idle.")]
    [SerializeField] private Chair workstationChair;

    [Header("Default State (Start of Day)")]
    [Tooltip("Leave empty to automatically use the NPC's starting position/rotation in the scene.")]
    [SerializeField] private Transform defaultTransform;
    [SerializeField] private NpcAnimAction defaultAnimation = NpcAnimAction.AtDesk;
    [Tooltip("Optional: dialogue to restore when resetting to default. Leave empty to keep current.")]
    [SerializeField] private SituationData defaultDialogue;
    [SerializeField] private bool disableInteractionInDefaultState;

    [Header("Stages")]
    [SerializeField] private List<NpcStage> stages = new List<NpcStage>();

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private bool isSubscribedToSituations;

    private void Awake()
    {
        if (this.npcToMove == null)
        {
            this.npcToMove = this.transform;
        }

        if (this.animationController == null)
        {
            this.animationController = this.GetComponentInChildren<NpcAnimationController>(true);
        }

        if (this.dialogueSystem == null)
        {
            this.dialogueSystem = this.GetComponentInChildren<DialogueSystem>(true);
        }

        this.initialPosition = this.npcToMove.position;
        this.initialRotation = this.npcToMove.rotation;
    }

    private void OnEnable()
    {
        this.Subscribe();
        this.EvaluateAllStages();
    }

    private void Start()
    {
        this.Subscribe();
        this.ResetToDefaultState();
        this.EvaluateAllStages();
    }

    private void OnDisable()
    {
        this.Unsubscribe();
    }

    [ContextMenu("Reset To Default State")]
    public void ResetToDefaultState()
    {
        if (this.npcToMove != null)
        {
            if (this.defaultTransform != null)
            {
                this.npcToMove.SetPositionAndRotation(this.defaultTransform.position, this.defaultTransform.rotation);
            }
            else
            {
                this.npcToMove.SetPositionAndRotation(this.initialPosition, this.initialRotation);
            }
        }

        this.ApplyAnimation(this.defaultAnimation);

        if (this.defaultDialogue != null && this.dialogueSystem != null)
        {
            this.dialogueSystem.SetDialogue(this.defaultDialogue, this.disableInteractionInDefaultState);
        }
    }

    private void Subscribe()
    {
        if (!this.isSubscribedToSituations && SituationManager.Instance != null)
        {
            SituationManager.Instance.OnSituationStateChange += this.OnSituationStateChanged;
            SituationManager.Instance.RuntimeReady += this.EvaluateAllStages;
            this.isSubscribedToSituations = true;
        }
    }

    private void Unsubscribe()
    {
        if (this.isSubscribedToSituations && SituationManager.Instance != null)
        {
            SituationManager.Instance.OnSituationStateChange -= this.OnSituationStateChanged;
            SituationManager.Instance.RuntimeReady -= this.EvaluateAllStages;
            this.isSubscribedToSituations = false;
        }
    }

    private void OnSituationStateChanged(SituationData changedSituation)
    {
        if (changedSituation == null || SituationManager.Instance == null) return;

        SituationStateEnum currentState = SituationManager.Instance.GetSituationState(changedSituation);

        foreach (NpcStage stage in this.stages)
        {
            if (stage.hasTriggered || stage.triggerSituation != changedSituation) continue;

            if (this.IsTriggerMet(stage.triggerWhen, currentState))
            {
                this.ApplyStage(stage);
            }
        }
    }

    private void EvaluateAllStages()
    {
        Debug.Log(
        $"EvaluateAllStages called on '{gameObject.name}' Active:{gameObject.activeInHierarchy} Enabled:{enabled}",
        this);
        if (SituationManager.Instance == null || !SituationManager.Instance.IsReady) return;

        foreach (NpcStage stage in this.stages)
        {
            if (stage.hasTriggered || stage.triggerSituation == null) continue;

            SituationStateEnum currentState = SituationManager.Instance.GetSituationState(stage.triggerSituation);
            if (this.IsTriggerMet(stage.triggerWhen, currentState))
            {
                this.ApplyStage(stage);
            }
        }
    }

    private bool IsTriggerMet(StageTrigger trigger, SituationStateEnum state)
    {
        return trigger switch
        {
            StageTrigger.OnSuccess => state == SituationStateEnum.Success,
            StageTrigger.OnFailed => state == SituationStateEnum.Failed,
            StageTrigger.OnCompleted => state == SituationStateEnum.Success
                                     || state == SituationStateEnum.Failed,
            StageTrigger.OnActive => state == SituationStateEnum.Active,
            _ => false
        };
    }

    private void ApplyStage(NpcStage stage)
    {
        stage.hasTriggered = true;

        if (stage.targetTransform != null && this.npcToMove != null)
        {
            this.npcToMove.SetPositionAndRotation(stage.targetTransform.position, stage.targetTransform.rotation);
        }

        this.ApplyAnimation(stage.animation);

        if (stage.newDialogue != null && this.dialogueSystem != null)
        {
            this.dialogueSystem.SetDialogue(stage.newDialogue, stage.disableInteraction);
        }

        stage.onStageApplied?.Invoke();
    }

    private void ApplyAnimation(NpcAnimAction animAction)
    {
        if (this.animationController != null)
        {
            switch (animAction)
            {
                case NpcAnimAction.Idle:
                    this.animationController.isIdle();
                    break;
                case NpcAnimAction.Sitting:
                    this.animationController.isSitting();
                    break;
                case NpcAnimAction.AtDesk:
                    this.animationController.isAtDesk();
                    break;
            }
        }

        if (this.workstationChair != null)
        {
            switch (animAction)
            {
                case NpcAnimAction.Idle:
                    this.workstationChair.SetOccupied(false);
                    break;
                case NpcAnimAction.Sitting:
                case NpcAnimAction.AtDesk:
                    this.workstationChair.SetOccupied(true);
                    break;
            }
        }
    }
}