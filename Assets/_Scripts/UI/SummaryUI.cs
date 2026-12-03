using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // Added for the Button

/// <summary>
/// Author: https://github.com/iHateThisName
/// </summary>
public class SummaryUI : MonoBehaviour {
    [Header("References")]
    [SerializeField] private RectTransform summaryContainer;
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private RectTransform contentContainer; // Reference to the container for content elements
    [SerializeField] private GameObject contentElementPrefab; // Reference to the prefab for content elements

    [SerializeField] private Image gradeImage;

    [Header("Navigation")]
    [SerializeField] private Button mainMenuButton; // Drag your UI Button here in the Inspector

    [Header("Grade Sprites")]
    private Sprite GradeS => GameManager.Instance.GradeS;
    private Sprite GradeA => GameManager.Instance.GradeA;
    private Sprite GradeB => GameManager.Instance.GradeB;
    private Sprite GradeC => GameManager.Instance.GradeC;

    private ConditionTracker conditionTracker;
    private SummaryDTO summaryDTO;

    private void OnEnable() {
        conditionTracker = ConditionTracker.Instance;

        if (conditionTracker != null) {
            conditionTracker.OnConditionStateChanged += OnConditionStateChanged;
        } else {
            Debug.LogError(
                "SummaryUI requires an initialized ConditionTracker.", this);
        }

        // Subscribe to the button click
        if (mainMenuButton != null) {
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }
    }

    private void OnDisable() {
        if (conditionTracker != null) {
            conditionTracker.OnConditionStateChanged -= OnConditionStateChanged;
        }

        conditionTracker = null;

        // Unsubscribe to prevent memory leaks
        if (mainMenuButton != null) {
            mainMenuButton.onClick.RemoveListener(GoToMainMenu);
        }
    }

    private void Awake() {
        this.summaryContainer.gameObject.SetActive(false);
        this.gradeImage.enabled = false;
    }
    private void OnConditionStateChanged(ConditionTracker.ConditionState state) {
        if (state.Condition == ConditionTracker.ConditionEnum.ShowSummary &&
            state.ExpectedState) {
            DisplayEndOfTheDaySummary();
        }
    }

    [ContextMenu("Display End of the Day Summary")]
    public void DisplayEndOfTheDaySummary() {
        GameManager.Instance.CurrentPlayerState = EnumPlayerState.Summary;
        List<SituationData> allSituations = SituationManager.Instance.Situations;

        int totalEmails = 0;
        int completedEmails = 0;
        int ReportedScams = 0;
        int AcceptedScams = 0;
        int AcceptedLegitimate = 0;
        int ReportedLegitimate = 0;
        int CorrectlyScamReportedOptions = 0;
        int MissedScamReportedOptions = 0;
        int InCorrectSeletionOptions = 0;
        int TotalNonMainTask = 0;
        int totalNonMailMainTask = 0;
        int acceptedNoneMainTask = 0;
        int totalCallData = 0;
        int totalDialogueData = 0;

        foreach (SituationData situationData in allSituations) {


            if (situationData is MailData) {
                MailData mailData = situationData as MailData;
                if (mailData.TaskType == TaskData.TaskTypeEnum.None) continue;
                totalEmails++;
                if (situationData.IsCompleted) completedEmails++;
                // Non Main
                if (mailData.TaskType != TaskData.TaskTypeEnum.Main) {
                    totalNonMailMainTask++;
                    TotalNonMainTask++;
                    if (mailData.IsCompleted) acceptedNoneMainTask++;
                    continue;
                }

                SituationManager.Instance.TryGetMailResolution(mailData, out MailResolution resolution);
                if (resolution == null) continue;

                //if (mailData.MailType == CommunicationTypeEnum.Scam) {
                switch (resolution.Outcome) {
                    case MailOutcome.AcceptedScam: // This is a scam that the player accepted, which is bad.
                        AcceptedScams++;
                        break;

                    case MailOutcome.ReportedScam: // This is a scam that the player reported, which is good.
                        ReportedScams++;
                        CorrectlyScamReportedOptions += resolution.EvidenceScore.CorrectSelections;
                        MissedScamReportedOptions += resolution.EvidenceScore.MissedFlags;
                        InCorrectSeletionOptions += resolution.EvidenceScore.IncorrectSelections;
                        break;

                    case MailOutcome.AcceptedLegitimate: // This is a legitimate email that the player accepted, which is good.
                        AcceptedLegitimate++;
                        break;

                    case MailOutcome.ReportedLegitimate: // This is a legitimate email that the player reported, which is bad.
                        ReportedLegitimate++;
                        break;
                    default:
                        Debug.LogWarning($"Unhandled mail outcome: {resolution.Outcome}");
                        break;

                }

            } else if (situationData is CallData) {
                // Missing logic
                totalCallData++;
            } else if (situationData is DialogueAsset) {
                // Missing logic
                totalDialogueData++;

            } else if (situationData is TaskData) {
                TaskData taskData = situationData as TaskData;

                if (taskData.TaskType != TaskData.TaskTypeEnum.Main) {
                    TotalNonMainTask++;
                    if (taskData.IsCompleted) acceptedNoneMainTask++;
                    continue;
                }
            }

        }
        int totalScamEmail = ReportedScams + AcceptedScams;

        GradeEnum gradeEnum = CalculateGrade(totalEmails: totalEmails,
                                             totalScamEmail: totalScamEmail,
                                             completedEmails: completedEmails,
                                             correctlyScamReportedPointsOptions: (totalScamEmail * 5) - MissedScamReportedOptions - InCorrectSeletionOptions - (AcceptedScams * 5),
                                             totalNoneMainTasks: TotalNonMainTask,
                                             acceptedNoneMainTask: acceptedNoneMainTask);

        List<(string identifier, string score)> content = new List<(string identifier, string score)> {
            (identifier: "Emails Handled", score: $"{completedEmails}/{totalEmails}"),
            (identifier: "Optional Tasks", score: $"{acceptedNoneMainTask}/{TotalNonMainTask}"),
            (identifier: "Scams Reported", score: $"{ReportedScams}/{totalScamEmail}"),
            (identifier: "Legitimate Emails Accepted", score: $"{AcceptedLegitimate}/{AcceptedLegitimate + ReportedLegitimate}"),
            (identifier: "Correctly Reported Scams Option", score: $"{(totalScamEmail * 5) - MissedScamReportedOptions - InCorrectSeletionOptions - (AcceptedScams * 5)}/{totalScamEmail * 5}"),
            //(identifier: "Missed Reported Scams Option", score: $"{MissedScamReportedOptions + (AcceptedScams * 5)}"),
            (identifier: "Grade", score: $"{gradeEnum}")
        };

        PopulateSummaryContent(content);
        SetGradeImage(gradeEnum);

        this.summaryContainer.gameObject.SetActive(true);

        GameManager.Instance.SetSummary(new SummaryDTO(highestGrade: gradeEnum, calenderText: $"Emails: {completedEmails}/{totalEmails}"));

    }

    public GradeEnum CalculateGrade(int totalEmails, int totalScamEmail, int completedEmails, int correctlyScamReportedPointsOptions, int totalNoneMainTasks, int acceptedNoneMainTask) {
        float completionRate = (float)completedEmails / totalEmails;
        float scamReportOptionRate = (float)correctlyScamReportedPointsOptions / (totalScamEmail * 5);
        float optionalRate = (float)acceptedNoneMainTask / totalNoneMainTasks;

        if (completionRate >= 0.9f && scamReportOptionRate >= 0.9f && optionalRate >= 0.9f) {
            return GradeEnum.S;

        } else if (completionRate >= 0.9f && scamReportOptionRate >= 0.9f) {
            return GradeEnum.A;

        } else if (completionRate >= 0.6f && scamReportOptionRate >= 0.7f) {
            return GradeEnum.B;

        } else {
            return GradeEnum.C;
        }
    }
    private void PopulateSummaryContent(List<(string identifier, string score)> contents) {

        foreach ((string identifier, string score) content in contents) {
            SummaryUIElement element = Instantiate(this.contentElementPrefab, this.contentContainer).GetComponent<SummaryUIElement>();
            element.Initialize(content.identifier, content.score);
        }
    }

    private void SetGradeImage(GradeEnum grade) {
        this.gradeImage.sprite = GameManager.Instance.GetGradeStamp(grade);
        this.gradeImage.enabled = true;
    }

    public void GoToMainMenu() {
        if (GameSceneManager.Instance != null) {
            GameSceneManager.Instance.LoadScene(GameSceneManager.Instance.mainMenuScene);
        } else {
            Debug.LogError("GameSceneManager is missing!", this);
        }
    }

}
public enum GradeEnum : int { None = -1, F = 0, C = 1, B = 2, A = 3, S = 4 }