using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DeskRewardManager : MonoBehaviour
{
    public static DeskRewardManager Instance { get; private set; }

    [Tooltip("Drag the 5 pre-placed reward GameObjects from the Hierarchy here in unlock order.")]
    [SerializeField] private List<GameObject> deskRewards = new List<GameObject>();

    [Header("Audio")]
    [Tooltip("The sound effect to play when a reward pops onto the desk.")]
    [SerializeField] private AudioClip popSoundEffect;
    [SerializeField, Range(0f, 1f)] private float popVolume = 0.8f;

    private readonly Dictionary<GameObject, Vector3> originalScales = new Dictionary<GameObject, Vector3>();

    private void Awake()
    {
        Instance = this;

        if (this.deskRewards == null) return;

        foreach (GameObject reward in this.deskRewards)
        {
            if (reward == null) continue;

            this.originalScales[reward] = reward.transform.localScale;
            reward.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SpawnNextReward()
    {
        if (this.deskRewards == null || this.deskRewards.Count == 0) return;

        GameObject targetReward = this.FindNextHiddenReward();
        if (targetReward == null) return;

        Vector3 targetScale = this.originalScales.TryGetValue(targetReward, out Vector3 savedScale)
            ? savedScale
            : targetReward.transform.localScale;

        targetReward.transform.DOKill();
        targetReward.transform.localScale = Vector3.zero;
        targetReward.SetActive(true);

        if (AudioManager.Instance != null && this.popSoundEffect != null)
        {
            AudioManager.Instance.PlaySFX(this.popSoundEffect, this.popVolume);
        }

        targetReward.transform.DOScale(targetScale, 0.5f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void ClearAllRewards()
    {
        if (this.deskRewards == null) return;

        foreach (GameObject reward in this.deskRewards)
        {
            if (reward == null) continue;

            reward.transform.DOKill();
            reward.SetActive(false);
        }
    }

    private GameObject FindNextHiddenReward()
    {
        foreach (GameObject reward in this.deskRewards)
        {
            if (reward != null && !reward.activeSelf)
            {
                return reward;
            }
        }

        return null;
    }
}