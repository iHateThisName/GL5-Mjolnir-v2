using UnityEngine;

public class NpcAnimationController : MonoBehaviour
{
    public enum DefaultAnimationState
    {
        None,
        Idle,
        Sitting,
        AtDesk
    }

    [SerializeField] private Animator animator;
    [Tooltip("Optional: forces this animation every time the NPC is enabled (e.g., set to Sitting for meeting-room NPCs).")]
    [SerializeField] private DefaultAnimationState stateOnEnable = DefaultAnimationState.None;

    private string lastTrigger;

    private void Awake()
    {
        if (this.animator == null)
        {
            this.animator = this.GetComponentInChildren<Animator>();
        }

        if (this.animator != null)
        {
            this.animator.keepAnimatorStateOnDisable = true;
        }
    }

    private void OnEnable()
    {
        if (this.animator == null) return;

        if (this.stateOnEnable != DefaultAnimationState.None)
        {
            this.ApplyTrigger(this.GetTriggerForState(this.stateOnEnable));
        }
        else if (!string.IsNullOrEmpty(this.lastTrigger))
        {
            this.ApplyTrigger(this.lastTrigger);
        }
    }

    [ContextMenu("Play idle")]
    public void isIdle()
    {
        this.ApplyTrigger("isIdle");
    }

    [ContextMenu("Play sitting")]
    public void isSitting()
    {
        this.ApplyTrigger("isSitting");
    }

    [ContextMenu("Is at desk")]
    public void isAtDesk()
    {
        this.ApplyTrigger("isAtDesk");
    }

    private void ApplyTrigger(string triggerName)
    {
        this.lastTrigger = triggerName;

        if (this.animator == null || !this.animator.isActiveAndEnabled) return;

        this.animator.ResetTrigger("isIdle");
        this.animator.ResetTrigger("isSitting");
        this.animator.ResetTrigger("isAtDesk");
        this.animator.SetTrigger(triggerName);
    }

    private string GetTriggerForState(DefaultAnimationState state)
    {
        return state switch
        {
            DefaultAnimationState.Idle => "isIdle",
            DefaultAnimationState.Sitting => "isSitting",
            DefaultAnimationState.AtDesk => "isAtDesk",
            _ => string.Empty
        };
    }
}