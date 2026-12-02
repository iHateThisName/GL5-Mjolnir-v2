using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Author: https://github.com/iHateThisName
/// </summary>

public class FeedbackUIController : MonoBehaviour {

    [Header("Sprites")]
    [SerializeField] private Sprite positiveFeedbackSprite;
    [SerializeField] private Sprite negativeFeedbackSprite;

    [Header("UI Elements")]
    [SerializeField] private Image feedbackImage;
    [SerializeField] private RectTransform feedbackContainer;

    private void OnEnable() {
        SituationManager.Instance.OnSituationStateChange += OnSituationStateChange;
    }

    private void OnDisable() {
        if (SituationManager.Instance != null) {
            SituationManager.Instance.OnSituationStateChange -= OnSituationStateChange;
        }

        this.feedbackImage.DOKill();

    }

    private void OnSituationStateChange(SituationData data) {
        if (!data.IsCompleted) return;
        TaskData taskData = data as TaskData;
        if (taskData == null || taskData.TaskType == TaskData.TaskTypeEnum.None) return;
        SituationManager.SituationStateEnum situationStateEnum = data.SituationStateEnum;


        if (situationStateEnum == SituationManager.SituationStateEnum.Success) {
            ShowFlower(isPositiveFeedback: true);

        } else if (situationStateEnum == SituationManager.SituationStateEnum.Failed) {
            ShowFlower(isPositiveFeedback: false);
        }
    }

    public void ShowFlower(bool isPositiveFeedback) {

        if (isPositiveFeedback) {
            this.feedbackImage.sprite = this.positiveFeedbackSprite;
        } else {
            this.feedbackImage.sprite = this.negativeFeedbackSprite;
        }

        this.feedbackImage.DOFade(1f, 0.5f).OnComplete(() => {

            this.feedbackImage.DOFade(0f, 0.5f).SetDelay(3f);
        });

        this.feedbackImage.transform.DOShakePosition(duration: 0.5f, strength: new Vector3(10f, 10f, 0f), vibrato: 10, randomness: 90f);
    }
}
