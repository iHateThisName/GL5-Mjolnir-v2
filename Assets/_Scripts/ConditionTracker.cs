using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

/// <summary>
/// Author: https://github.com/iHateThisName
/// 
/// Centralized manager responsible for tracking and querying global game conditions.
/// Conditions represent boolean world or gameplay states that other systems can
/// read or modify in order to coordinate game progression, tasks, events, and interactions.
///
/// Examples:
/// - Tutorial has been completed.
/// - Printer is on fire
///
/// This class acts as a shared source of truth for condition-based logic.
/// </summary>

[DefaultExecutionOrder(-10)]
public class ConditionTracker : Singleton<ConditionTracker> {
    /// <summary>
    /// Event fired whenever a condition is updated via SetCondition.
    /// Subscribers receive the ConditionState that was applied.
    /// </summary>
    public event System.Action<ConditionState> OnConditionStateChanged;


    // HashSet to store the current conditions. Using a HashSet allows for less expensive lookups and ensures that each condition is unique(Not allwing duplicates).
    private readonly HashSet<ConditionEnum> conditions = new HashSet<ConditionEnum>();

    /// <summary>
    /// Checks whether the specified condition is currently active.
    /// </summary>
    /// <param name="condition">The condition to check.</param>
    /// <returns>
    /// True if the condition is currently active; otherwise false.
    /// </returns>
    public bool HasCondition(ConditionEnum condition) {
        return conditions.Contains(condition);
    }

    public bool HasConditions(ConditionEnum[] conditions) {
        foreach (ConditionEnum condition in conditions) {
            if (!HasCondition(condition)) {
                return false;
            }
        }
        return true;
    }

    [ContextMenu("Debug true conditions")]
    public void DebugTrueConditions() {
        StringBuilder stringBuilder = new StringBuilder();

        stringBuilder.AppendLine($"True Conditions are in total {this.conditions.Count} and are as followed: ");

        foreach (ConditionEnum condition in conditions) {
            stringBuilder.AppendLine($"{condition}");
        }

        Debug.Log(stringBuilder.ToString());
    }

    [ContextMenu("Debug set test conditon to true")]
    public void DebugRaiseTestCondtion() => this.SetCondition(new ConditionState(condition: ConditionEnum.TestCondition, expectedState: true));

    [ContextMenu("Debug set test conditon to false")]
    public void DebugUnRaiseTestCondtion() => this.SetCondition(new ConditionState(condition: ConditionEnum.TestCondition, expectedState: false));

    public void SetCondition(ConditionStateSO conditionStateSO) => SetCondition(new ConditionState(conditionStateSO.Condition, conditionStateSO.ExpectedState));

    /// <summary>
    /// Updates the state of a condition.
    ///
    /// If the expected state is true, the condition is activated.
    /// If the expected state is false, the condition is deactivated.
    /// </summary>
    /// <param name="conditionState">
    /// Contains the target condition and the state it should be set to.
    /// </param>
    public void SetCondition(ConditionState conditionState) {
        if (conditionState.Condition == ConditionEnum.None) {
            Debug.LogWarning("ConditionEnum.None should never be used.");
            return;
        }


        if (conditionState.ExpectedState && !this.conditions.Contains(conditionState.Condition)) {
            // Raise the condition
            this.conditions.Add(conditionState.Condition);
            OnConditionStateChanged?.Invoke(conditionState);


        } else if (!conditionState.ExpectedState && this.conditions.Contains(conditionState.Condition)) {
            // Un-Raise the condition
            this.conditions.Remove(conditionState.Condition);
            OnConditionStateChanged?.Invoke(conditionState);
        }

    }

    /// <summary>
    /// Retrieves the current state of a condition.
    /// </summary>
    /// <param name="condition">The condition to retrieve.</param>
    /// <returns>
    /// A ConditionState containing the condition and its current state.
    /// </returns>
    public ConditionState GetCondition(ConditionEnum condition) {
        ConditionState state = new ConditionState(condition, this.HasCondition(condition));
        return state;
    }

    /// <summary>
    /// Defines all trackable game conditions used by the ConditionTracker.
    /// Each value represents a boolean world state that may influence
    /// gameplay, task availability, event triggering, or progression.
    /// </summary>
    [System.Serializable]
    public enum ConditionEnum : int {
        None = 0, // Should never be used.
        HasCompletedTutorial = 1,
        HasFailedPhisingEmail = 2,
        IsDayComplete = 6,
        ShowSummary = 14,
        HasExitedElevator = 15,

        CameraShowComputer = 16,
        IsTurorialWelcomeCompleted = 17,

        // Emails
        ShowSusanneKeyEmail = 8,
        HasFalselyReported = 12,
        HasHandledMailCorrectly = 13,

        // Scams
        HasBeenScammed = 11,
        FailedPasswordExpiredScam = 3,
        SuccededPasswordExpiredScam = 7,
        HasCompletedMeeting = 4,

        //Company
        DeletedCompanyMail = 5,

        // test
        TestCondition = 9,

        // Cutscene
        IsPlayingCutscene = 10,

        // Dialogue
        ShowBruceUniqueDialogue01 = 18,
        IsBruceUniqueDialogue02Done = 19,
        IsCourtnieUniqueDialogue01Done = 20,
        IsCourtnieUniqueDialogue02Done = 21,
        IsHarperUniqueDialogue01Done = 22,
        IsHarperUniqueDialogue02Done = 23,
        IsLindaUniqueDialogue01Done = 24,
        IsLindaUniqueDialogue02Done = 25,
        IsRogerUniqueDialogue01Done = 26,
        IsRogerUniqueDialogue02Done = 27,
        //Final Promotion
        FinalMeeting = 28,

        //SideTasks
        IsMicrowaveOnFire = 29,
        IsHamsterMissing = 30,
        IsHoldingHamster = 31,
        IsHackedPopUp = 32,
    }

    /// <summary>
    /// Represents a condition together with its expected state.
    /// This can be build upon to define complex condition requirements or how it interacts with tasks, events, or interactions.
    /// </summary>
    [System.Serializable]
    public class ConditionState {
        public ConditionEnum Condition; // The condition that this state is about
        public bool ExpectedState; // The expected state of the condition (true for active, false for inactive)
        public bool IsMet() => ConditionTracker.Instance.HasCondition(this.Condition) == this.ExpectedState;
        public ConditionState(ConditionEnum condition, bool expectedState) {
            this.Condition = condition;
            this.ExpectedState = expectedState;
        }
    }
}
