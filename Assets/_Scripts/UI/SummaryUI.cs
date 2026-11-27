using System.Collections.Generic;
using System.Text;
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
    [SerializeField] private Sprite gradeS;
    [SerializeField] private Sprite gradeA;
    [SerializeField] private Sprite gradeB;
    [SerializeField] private Sprite gradeC;

    private ConditionTracker conditionTracker;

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

        foreach (SituationData situationData in allSituations) {


            if (situationData is MailData) {
                totalEmails++;
                if (situationData.IsCompleted) completedEmails++;
                // Mail

                MailData mailData = situationData as MailData;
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
            }

        }
        int totalScamEmail = ReportedScams + AcceptedScams;

        GradeEnum gradeEnum = CalculateGrade(totalEmails: totalEmails, totalScamEmail: totalScamEmail, completedEmails: completedEmails, correctlyScamReportedPointsOptions: (totalScamEmail * 5) - MissedScamReportedOptions - InCorrectSeletionOptions);
        List<(string identifier, string score)> content = new List<(string identifier, string score)> {
            (identifier: "Emails Handled", score: $"{completedEmails}/{totalEmails}"),
            (identifier: "Scams Reported", score: $"{ReportedScams}/{totalScamEmail}"),
            (identifier: "Legitimate Emails Accepted", score: $"{AcceptedLegitimate}/{totalEmails - totalScamEmail}"),
            (identifier: "Correctly Reported Scams Option", score: $"{(totalScamEmail * 5) - MissedScamReportedOptions - InCorrectSeletionOptions}/{totalScamEmail * 5}"),
            (identifier: "Missed Reported Scams Option", score: $"{MissedScamReportedOptions}"),
            (identifier: "Grade", score: $"{gradeEnum}")
        };

        PopulateSummaryContent(content);
        SetGradeImage(gradeEnum);

        this.summaryContainer.gameObject.SetActive(true);

    }

    public GradeEnum CalculateGrade(int totalEmails, int totalScamEmail, int completedEmails, int correctlyScamReportedPointsOptions) {
        float completionRate = (float)completedEmails / totalEmails;
        float scamReportOptionRate = (float)correctlyScamReportedPointsOptions / (totalScamEmail * 5);

        if (completionRate < 0.5f || scamReportOptionRate < 0.5f) {
            return GradeEnum.C;
        } else if (completionRate < 0.7f || scamReportOptionRate < 0.7f) {
            return GradeEnum.B;
        } else if (completionRate < 0.9f || scamReportOptionRate < 0.9f) {
            return GradeEnum.A;
        } else {
            return GradeEnum.S;
        }
    }
    private void PopulateSummaryContent(List<(string identifier, string score)> contents) {

        foreach ((string identifier, string score) content in contents) {
            SummaryUIElement element = Instantiate(this.contentElementPrefab, this.contentContainer).GetComponent<SummaryUIElement>();
            element.Initialize(content.identifier, content.score);
        }
    }

    private void SetGradeImage(GradeEnum grade) {

        switch (grade) {
            case GradeEnum.S:
                this.gradeImage.sprite = this.gradeS;
                break;
            case GradeEnum.A:
                this.gradeImage.sprite = this.gradeA;
                break;
            case GradeEnum.B:
                this.gradeImage.sprite = this.gradeB;
                break;
            case GradeEnum.C:
                this.gradeImage.sprite = this.gradeC;
                break;
            default:
                this.gradeImage.sprite = this.gradeC;
                break;
        }
        this.gradeImage.enabled = true;
    }

    //public void AddElement(string leftText, string rightText) {
    //    GameObject newElement = Instantiate(contentElementPrefab, contentContainer);
    //}

    //int completedEmails = mails.Count(mail => mail.IsCompleted);
    //int correctlyReportedScams = 0;

    //foreach (var mail in mails)
    //{
    //    if (manager.TryGetMailResolution(mail, out var resolution) &&
    //        resolution.Outcome == MailOutcome.ReportedScam)
    //    {
    //        correctlyReportedScams++;
    //    }
    //}

    //var summary = new StringBuilder();
    //summary.AppendLine($"Emails Handled: {completedEmails}/{mails.Count}");
    //summary.AppendLine(
    //    $"Scams Reported Correctly: {correctlyReportedScams}");
    //summary.AppendLine(
    //    $"Evidence Score: {manager.CurrentScamReportScore}/" +
    //    $"{manager.TotalScamReportScore}");

    //summaryText.text = summary.ToString();
    //summaryContainer.SetActive(true);



    public void GoToMainMenu() {
        if (GameSceneManager.Instance != null) {
            GameSceneManager.Instance.LoadScene(GameSceneManager.Instance.mainMenuScene);
        } else {
            Debug.LogError("GameSceneManager is missing!", this);
        }
    }

    public enum GradeEnum : int { F = 0, C = 1, B = 2, A = 3, S = 4 }
}