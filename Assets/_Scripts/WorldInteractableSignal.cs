using UnityEngine;

/// <summary>
/// Author: https://github.com/iHateThisName
/// </summary>

public class WorldInteractableSignal : MonoBehaviour {

    [SerializeField] private WorldInteractable worldInteractable;
    [SerializeField] private UnityEngine.Events.UnityEvent Interacted;
    [field: SerializeField] public ConditionTracker.ConditionState ConditionState { get; private set; }

    private void OnEnable() {
        this.worldInteractable.OnInteract += WorldInteractable_OnInteract;
    }

    private void OnDisable() {
        this.worldInteractable.OnInteract -= WorldInteractable_OnInteract;
        
    }

    private void WorldInteractable_OnInteract() {
        ConditionTracker.Instance.SetCondition(this.ConditionState);
        Interacted?.Invoke();
    }
}
