using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Author: https://github.com/iHateThisName
/// </summary>

public class CalenderUIController : MonoBehaviour {

    // Buttons
    [Header("Day Buttons")]
    [SerializeField] private Button dayOneMondayButton;
    [SerializeField] private Button dayTwoTuesdayButton;
    [SerializeField] private Button dayThreeWednesdayButton;
    [SerializeField] private Button dayFourThursdayButton;
    [SerializeField] private Button dayFiveFridayButton;

    [Header("Information panel")]
    [SerializeField] private TMP_Text titleTextInformation;
    [SerializeField] private TMP_Text descriptionTextInformation;
    [SerializeField] private Button startDayButton;

    [Header("Sound")]
    [SerializeField] private SFXController selectUISoundController;

    [Header("Day Refrences")]
    [SerializeField] private Image mondayStampImage;
    [SerializeField] private TMP_Text mondayText;
    [SerializeField] private Image tuesdayStampImage;
    [SerializeField] private TMP_Text tuesdayText;
    [SerializeField] private Image wednesdayStampImage;
    [SerializeField] private TMP_Text wednesdayText;

    private int currentSelectedDay = 0; // 0 means no day selected, 1-5 correspond to Monday-Friday, and -1 means an unknown button was pressed.

    private void OnEnable() {
        this.startDayButton?.onClick.AddListener(() => OnStartDayClicked());

        // Days
        this.dayOneMondayButton?.onClick.AddListener(() => OnDayButtonClicked(dayOneMondayButton));
        this.dayTwoTuesdayButton?.onClick.AddListener(() => OnDayButtonClicked(dayTwoTuesdayButton));
        this.dayThreeWednesdayButton?.onClick.AddListener(() => OnDayButtonClicked(dayThreeWednesdayButton));
        this.dayFourThursdayButton?.onClick.AddListener(() => OnDayButtonClicked(dayFourThursdayButton));
        this.dayFiveFridayButton?.onClick.AddListener(() => OnDayButtonClicked(dayFiveFridayButton));

        UpdateCalenderGrades();
    }

    private void OnDisable() {
        this.startDayButton?.onClick.RemoveAllListeners();

        // Days
        this.dayOneMondayButton?.onClick.RemoveAllListeners();
        this.dayTwoTuesdayButton?.onClick.RemoveAllListeners();
        this.dayThreeWednesdayButton?.onClick.RemoveAllListeners();
        this.dayFourThursdayButton?.onClick.RemoveAllListeners();
        this.dayFiveFridayButton?.onClick.RemoveAllListeners();
    }

    private void Start() {
        OnDayButtonClicked(this.dayTwoTuesdayButton, false); // Default to Monday on start.
    }

    private void UpdateCalenderGrades() {
        
        if (GameManager.Instance.Day01 != null && GameManager.Instance.Day01.IsAssaigned) {
            this.mondayText.text = GameManager.Instance.Day01.calenderText;
            this.mondayStampImage.sprite = GameManager.Instance.GetGradeStamp(GameManager.Instance.Day01.highestGrade);
            this.mondayStampImage.enabled = true;
        } else {
            this.mondayText.text = "The first day of work after the inccident...";
        }

        if (GameManager.Instance.Day02 != null && GameManager.Instance.Day02.IsAssaigned) {
            this.tuesdayText.text = GameManager.Instance.Day02.calenderText;
            this.tuesdayStampImage.sprite = GameManager.Instance.GetGradeStamp(GameManager.Instance.Day02.highestGrade);
            this.tuesdayStampImage.enabled = true;
        } else {
            this.tuesdayText.text = "Getting back to work...";
        }

        if (GameManager.Instance.Day03 != null && GameManager.Instance.Day03.IsAssaigned) {
            this.wednesdayText.text = GameManager.Instance.Day03.calenderText;
            this.wednesdayStampImage.sprite = GameManager.Instance.GetGradeStamp(GameManager.Instance.Day03.highestGrade);
            this.wednesdayStampImage.enabled = true;
        } else {
            this.wednesdayText.text = "I just need to get through this day...";
        }

    }
    private void OnStartDayClicked() {
        this.selectUISoundController?.PlaySFX();
        switch (currentSelectedDay) {
            case 1:
                Debug.Log("Starting Monday's level...");
                // Load Monday's level here
                GameManager.Instance.CurrentPlayerState = EnumPlayerState.Walking;
                GameSceneManager.Instance.LoadScene(GameSceneManager.Instance.levelOneScene);
                break;

            case 2:
                Debug.Log("Starting Tuesday's level...");
                // Load Tuesday's level here
                GameManager.Instance.CurrentPlayerState = EnumPlayerState.Walking;
                GameSceneManager.Instance.LoadScene(GameSceneManager.Instance.levelTwoScene);
                break;

            case 3:
                Debug.Log("Starting Wednesday's level...");
                // Load Wednesday's level here
                GameSceneManager.Instance.LoadScene(GameSceneManager.Instance.levelThreeScene);
                break;

            case 4:
                Debug.Log("Starting Thursday's level...");
                // Load Thursday's level here
                //GameSceneManager.Instance.LoadScene(GameSceneManager.Instance.levelFourScene);
                break;

            case 5:
                Debug.Log("Starting Friday's level...");
                // Load Friday's level here
                //GameSceneManager.Instance.LoadScene(GameSceneManager.Instance.levelFiveScene);
                break;

            default:
                Debug.LogWarning("No day selected or unknown day. Cannot start the level.");
                break;
        }
    }

    private void OnDayButtonClicked(Button dayButton, bool playSound = true) {
        int dayNumber = GetDayNumberFromButton(dayButton);
        if (dayNumber == -1) return; // Unknown button, do nothing.

        if (playSound) {
            this.selectUISoundController?.PlaySFX();
        }

        StringBuilder information = new StringBuilder();
        switch (dayNumber) {
            case 1:
                this.titleTextInformation.text = "Monday";
                information.AppendLine("The first day of work after the inccident.");
                information.AppendLine("I hope Gerald will be ok.");
                information.AppendLine("...");
                information.AppendLine("");
                information.AppendLine("Well, back to work after the weekend.");
                information.AppendLine("Everyone is probobly a bit slow today.");
                information.AppendLine("So not much stress today, i hope.");
                break;
            case 2:
                this.titleTextInformation.text = "Tuesday";
                information.AppendLine("Getting back to work.");
                information.AppendLine("This Tuesday gonna be different.");
                information.AppendLine("No mistake.");
                information.AppendLine("No failers.");
                break;
            case 3:
                this.titleTextInformation.text = "Wednesday";
                information.AppendLine("I just need to get through this day without too many mistakes.");
                information.AppendLine("How hard can it be?");
                break;
            case 4:
                this.titleTextInformation.text = "Thursday";
                information.AppendLine("This Thursday gonna be different.");
                information.AppendLine("No mistake.");
                information.AppendLine("No failers.");
                information.AppendLine("...");
                information.AppendLine("yeah...");
                break;
            case 5:
                this.titleTextInformation.text = "Friday";
                information.AppendLine("Final push before the weekend.");
                information.AppendLine("I just need to get through this day without too many mistakes.");
                information.AppendLine("How hard can it be?");
                break;
            default:
                Debug.LogWarning("Unknown day number: " + dayNumber);
                ResetInformationPanel();
                return;
        }

        this.descriptionTextInformation.text = information.ToString();
        this.currentSelectedDay = dayNumber;

        Debug.Log($"Day button clicked: {dayButton.name}, Day number: {dayNumber}");
    }
    private int GetDayNumberFromButton(Button button) {
        if (button == dayOneMondayButton) return 1;
        else if (button == dayTwoTuesdayButton) return 2;
        else if (button == dayThreeWednesdayButton) return 3;
        else if (button == dayFourThursdayButton) return 4;
        else if (button == dayFiveFridayButton) return 5;

        // Button does not match any known buttons, log a warning and return -1
        Debug.LogWarning("Unknown button pressed: " + button.name);
        return -1; // Return -1 for unknown buttons
    }

    private void ResetInformationPanel() {
        this.titleTextInformation.text = "Select a day to view information.";
        this.descriptionTextInformation.text = "";
    }
}
