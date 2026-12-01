using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MailUIController : MonoBehaviour
{
    private enum MailState { Home, InboxList, ReadingInbox }

    private struct FlagVisualSnapshot
    {
        public Button Button;
        public Graphic TargetGraphic;
        public RectTransform Rect;
        public Color OriginalColor;
        public Vector3 OriginalScale;
        public Quaternion OriginalRotation;
    }

    private MailState currentState;

    private readonly HashSet<MailRedFlag> selectedFlags =
        new HashSet<MailRedFlag>();

    private readonly Dictionary<MailRedFlag, FlagVisualSnapshot> flagVisuals =
        new Dictionary<MailRedFlag, FlagVisualSnapshot>();

    [SerializeField] private MailSelectedController mailSelectedController;

    [Header("Panels")]
    [SerializeField] private GameObject leftContainer;
    [SerializeField] private GameObject emailListPanel;
    [SerializeField] private GameObject emailPanel;

    [Header("Navigation")]
    // Left Sidebar Buttons
    [SerializeField] private Button sidebarInboxButton;
    [SerializeField] private Button sidebarSpoofedAddressButton;
    [SerializeField] private Button sidebarSuspiciousLinkButton;
    [SerializeField] private Button sidebarUrgencyButton;
    [SerializeField] private Button sidebarBadFileExtensionButton;
    [SerializeField] private Button sidebarAskingForCredentailsButton;
    // Button used to navigate back.
    [SerializeField] private Button backButton;
    [SerializeField] private Button[] closeCurrentWindowButton;

    [SerializeField] private Button[] closeInformationPanelButtons;

    [Header("Report Overlay")]
    [SerializeField] private GameObject reportOverlay;
    [SerializeField] private Button submitReportButton;
    [SerializeField] private Button cancelReportButton;

    [Header("Report Feedback Animation")]
    [SerializeField] private Color correctFlagColor = new Color(0.30f, 0.80f, 0.40f, 1f);
    [SerializeField] private Color missedFlagColor = new Color(1.00f, 0.75f, 0.20f, 1f);
    [SerializeField] private Color wrongFlagColor = new Color(0.92f, 0.30f, 0.30f, 1f);
    [SerializeField] private float revealStaggerDelay = 0.14f;
    [SerializeField] private float feedbackHoldDuration = 2.0f;

    [Header("Spoofed Address")]
    [SerializeField] private Button spoofedAddressButton;
    [SerializeField] private GameObject spoofedAddressCheckMark;

    [Header("Suspicious Link URL")]
    [SerializeField] private Button suspiciousLinkButton;
    [SerializeField] private GameObject suspiciousLinkCheckMark;

    [Header("Urgency / Fear")]
    [SerializeField] private Button urgencyFearButton;
    [SerializeField] private GameObject urgencyFearCheckMark;

    [Header("Bad File Extension")]
    [SerializeField] private Button badFileExtensionButton;
    [SerializeField] private GameObject badFileExtensionCheckMark;

    [Header("Asking for Credentials")]
    [SerializeField] private Button credentialsButton;
    [SerializeField] private GameObject credentialsCheckMark;

    [Header("Information Window")]
    [SerializeField] private RectTransform InformationPanel;
    [SerializeField] private RectTransform spoofedAddressContainer;
    [SerializeField] private RectTransform suspiciousLinkContainer;
    [SerializeField] private RectTransform urgencyContainer;
    [SerializeField] private RectTransform badFileExtensionContainer;
    [SerializeField] private RectTransform askingForCredentialsContainer;
    private Button CurrentActiveInformationButton = null;

    private Sequence reportFeedbackSequence;
    private bool isRevealingReportFeedback;

    private static readonly MailRedFlag[] ChecklistOrder = {
        MailRedFlag.SpoofedAddress,
        MailRedFlag.SuspiciousLinkUrl,
        MailRedFlag.UrgencyOrFear,
        MailRedFlag.BadFileExtension,
        MailRedFlag.AskingForCredentials
    };

    private bool Busy =>
        isRevealingReportFeedback ||
        (mailSelectedController != null && mailSelectedController.IsBusy);

    private bool ReportOpen =>
        reportOverlay != null &&
        reportOverlay.activeSelf;

    private void Awake()
    {
        CacheFlagVisuals();
        ResetChecklist();
        SetReportVisible(false);
        Show(MailState.Home);

        // Making sure the information panel is hidden at the start and that all the information containers are hidden as well.
        this.InformationPanel.gameObject.SetActive(false);
        this.spoofedAddressContainer.gameObject.SetActive(false);
        this.suspiciousLinkContainer.gameObject.SetActive(false);
        this.urgencyContainer.gameObject.SetActive(false);
        this.badFileExtensionContainer.gameObject.SetActive(false);
        this.askingForCredentialsContainer.gameObject.SetActive(false);
        this.CurrentActiveInformationButton = null;
    }

    private void OnEnable()
    {
        SetButtonListeners(true);

        if (mailSelectedController != null)
        {
            mailSelectedController.ReportRequested += OpenReport;
            mailSelectedController.selectedMailOpened.AddListener(
                OpenEmailReadView);
            mailSelectedController.selectedMailFinished.AddListener(
                OnMailFinished);
        }
    }

    private void OnDisable()
    {
        SetButtonListeners(false);

        if (mailSelectedController != null)
        {
            mailSelectedController.ReportRequested -= OpenReport;
            mailSelectedController.selectedMailOpened.RemoveListener(
                OpenEmailReadView);
            mailSelectedController.selectedMailFinished.RemoveListener(
                OnMailFinished);
        }

        CancelReport();

        if (this.InformationPanel != null)
        {
            this.InformationPanel.DOKill();
        }
    }

    private void CacheFlagVisuals()
    {
        flagVisuals.Clear();
        RegisterFlagVisual(MailRedFlag.SpoofedAddress, spoofedAddressButton);
        RegisterFlagVisual(MailRedFlag.SuspiciousLinkUrl, suspiciousLinkButton);
        RegisterFlagVisual(MailRedFlag.UrgencyOrFear, urgencyFearButton);
        RegisterFlagVisual(MailRedFlag.BadFileExtension, badFileExtensionButton);
        RegisterFlagVisual(MailRedFlag.AskingForCredentials, credentialsButton);
    }

    private void RegisterFlagVisual(MailRedFlag flag, Button button)
    {
        if (button == null) return;

        Graphic graphic = button.targetGraphic != null
            ? button.targetGraphic
            : button.GetComponent<Image>();

        RectTransform rect = button.GetComponent<RectTransform>();

        flagVisuals[flag] = new FlagVisualSnapshot
        {
            Button = button,
            TargetGraphic = graphic,
            Rect = rect,
            OriginalColor = graphic != null ? graphic.color : Color.white,
            OriginalScale = rect != null ? rect.localScale : Vector3.one,
            OriginalRotation = rect != null ? rect.localRotation : Quaternion.identity
        };
    }

    private void SetButtonListeners(bool subscribe)
    {
        // Sidebar Buttons
        Bind(sidebarInboxButton, OpenInbox, subscribe);

        Bind(sidebarSpoofedAddressButton, OnSidebarSpoofedButton, subscribe);
        Bind(sidebarSuspiciousLinkButton, OnSidebarSuspiciousButton, subscribe);
        Bind(sidebarUrgencyButton, OnSidebarUrgencyButton, subscribe);
        Bind(sidebarBadFileExtensionButton, OnSidebarBadFileExtensionButton, subscribe);
        Bind(sidebarAskingForCredentailsButton, OnSidebarAskingForCredentialsButton, subscribe);

        foreach (Button button in closeInformationPanelButtons)
        {
            Bind(button, OnCloseInformationPanel, subscribe);
        }

        Bind(backButton, Back, subscribe);

        foreach (Button button in closeCurrentWindowButton)
        {
            Bind(button, () => this.mailSelectedController.ComputerController.CloseCurrentOpenComputerWindow(), subscribe);
        }

        Bind(submitReportButton, SubmitReport, subscribe);
        Bind(cancelReportButton, CancelReport, subscribe);

        Bind(spoofedAddressButton, ToggleSpoofedAddress, subscribe);
        Bind(suspiciousLinkButton, ToggleSuspiciousLink, subscribe);
        Bind(urgencyFearButton, ToggleUrgencyFear, subscribe);
        Bind(badFileExtensionButton, ToggleBadFileExtension, subscribe);
        Bind(credentialsButton, ToggleCredentials, subscribe);
    }

    [ContextMenu("On Sidebar Spoofed Address")] public void OnSidebarSpoofedButton() => OnInformationButton(sidebarSpoofedAddressButton);
    [ContextMenu("On Sidebar Suspicious Link")] public void OnSidebarSuspiciousButton() => OnInformationButton(sidebarSuspiciousLinkButton);
    [ContextMenu("On Sidebar Urgency")] public void OnSidebarUrgencyButton() => OnInformationButton(sidebarUrgencyButton);
    [ContextMenu("On Sidebar Bad File Extension")] public void OnSidebarBadFileExtensionButton() => OnInformationButton(sidebarBadFileExtensionButton);
    [ContextMenu("On Sidebar Asking for Credentials")] public void OnSidebarAskingForCredentialsButton() => OnInformationButton(sidebarAskingForCredentailsButton);

    private void OnInformationButton(Button button)
    {
        if (this.CurrentActiveInformationButton == null)
        {
            this.CurrentActiveInformationButton = button;
            this.InformationPanel.gameObject.SetActive(true);
            InformationWindowState(this.CurrentActiveInformationButton, true);

            this.InformationPanel.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.5f, 10, 1);

        }
        else if (this.CurrentActiveInformationButton == button)
        { // If the same button is clicked again, close the information window.
            this.InformationPanel.gameObject.SetActive(false);
            this.CurrentActiveInformationButton = null;
            InformationWindowState(button, false);

        }
        else
        { // If a different button is clicked, close the previous information window and open the new one.
            InformationWindowState(this.CurrentActiveInformationButton, false);

            this.CurrentActiveInformationButton = button;

            InformationWindowState(this.CurrentActiveInformationButton, true);
            this.InformationPanel.gameObject.SetActive(true);
            this.InformationPanel.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.5f, 10, 1);
        }
    }

    private void OnCloseInformationPanel()
    {
        if (this.CurrentActiveInformationButton == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Camera mainCamera = Camera.main;

        if (RectTransformUtility.RectangleContainsScreenPoint(sidebarSpoofedAddressButton.GetComponent<RectTransform>(), mousePosition, mainCamera))
        {
            this.sidebarSpoofedAddressButton.onClick.Invoke();

        }
        else if (RectTransformUtility.RectangleContainsScreenPoint(sidebarSuspiciousLinkButton.GetComponent<RectTransform>(), mousePosition, mainCamera))
        {
            this.sidebarSuspiciousLinkButton.onClick.Invoke();

        }
        else if (RectTransformUtility.RectangleContainsScreenPoint(sidebarUrgencyButton.GetComponent<RectTransform>(), mousePosition, mainCamera))
        {
            this.sidebarUrgencyButton.onClick.Invoke();

        }
        else if (RectTransformUtility.RectangleContainsScreenPoint(sidebarBadFileExtensionButton.GetComponent<RectTransform>(), mousePosition, mainCamera))
        {
            this.sidebarBadFileExtensionButton.onClick.Invoke();

        }
        else if (RectTransformUtility.RectangleContainsScreenPoint(sidebarAskingForCredentailsButton.GetComponent<RectTransform>(), mousePosition, mainCamera))
        {
            this.sidebarAskingForCredentailsButton.onClick.Invoke();

        }
        else
        {
            this.CurrentActiveInformationButton.onClick.Invoke();
        }
    }

    private void InformationWindowState(Button button, bool active)
    {
        if (button == this.sidebarSuspiciousLinkButton)
        {
            this.suspiciousLinkContainer.gameObject.SetActive(active);

        }
        else if (button == this.sidebarSpoofedAddressButton)
        {
            this.spoofedAddressContainer.gameObject.SetActive(active);

        }
        else if (button == this.sidebarUrgencyButton)
        {
            this.urgencyContainer.gameObject.SetActive(active);

        }
        else if (button == this.sidebarBadFileExtensionButton)
        {
            this.badFileExtensionContainer.gameObject.SetActive(active);

        }
        else if (button == this.sidebarAskingForCredentailsButton)
        {
            this.askingForCredentialsContainer.gameObject.SetActive(active);
        }
    }

    private static void Bind(
        Button button,
        UnityAction callback,
        bool subscribe)
    {
        if (button == null)
            return;

        // Remove only this controller's listener, not unrelated listeners.
        button.onClick.RemoveListener(callback);

        if (subscribe)
            button.onClick.AddListener(callback);
    }

    private void ToggleSpoofedAddress() =>
        ToggleFlag(MailRedFlag.SpoofedAddress);

    private void ToggleSuspiciousLink() =>
        ToggleFlag(MailRedFlag.SuspiciousLinkUrl);

    private void ToggleUrgencyFear() =>
        ToggleFlag(MailRedFlag.UrgencyOrFear);

    private void ToggleBadFileExtension() =>
        ToggleFlag(MailRedFlag.BadFileExtension);

    private void ToggleCredentials() =>
        ToggleFlag(MailRedFlag.AskingForCredentials);

    private void ToggleFlag(MailRedFlag flag)
    {
        if (!ReportOpen || Busy)
            return;

        if (!selectedFlags.Add(flag))
            selectedFlags.Remove(flag);

        RefreshCheckMarks();
    }

    private void RefreshCheckMarks()
    {
        SetCheckMark(
            spoofedAddressCheckMark,
            MailRedFlag.SpoofedAddress);

        SetCheckMark(
            suspiciousLinkCheckMark,
            MailRedFlag.SuspiciousLinkUrl);

        SetCheckMark(
            urgencyFearCheckMark,
            MailRedFlag.UrgencyOrFear);

        SetCheckMark(
            badFileExtensionCheckMark,
            MailRedFlag.BadFileExtension);

        SetCheckMark(
            credentialsCheckMark,
            MailRedFlag.AskingForCredentials);
    }

    private void SetCheckMark(GameObject checkMark, MailRedFlag flag)
    {
        if (checkMark != null)
            checkMark.SetActive(selectedFlags.Contains(flag));
    }

    private void ResetChecklist()
    {
        KillFeedbackSequence();
        selectedFlags.Clear();
        RefreshCheckMarks();
        ResetFlagVisuals();

        if (submitReportButton != null)
            submitReportButton.interactable = true;

        if (cancelReportButton != null)
            cancelReportButton.interactable = true;
    }

    private void ResetFlagVisuals()
    {
        foreach (FlagVisualSnapshot snapshot in flagVisuals.Values)
        {
            if (snapshot.TargetGraphic != null)
            {
                snapshot.TargetGraphic.DOKill();
                snapshot.TargetGraphic.color = snapshot.OriginalColor;
            }

            if (snapshot.Rect != null)
            {
                snapshot.Rect.DOKill();
                snapshot.Rect.localScale = snapshot.OriginalScale;
                snapshot.Rect.localRotation = snapshot.OriginalRotation;
            }
        }
    }

    private void KillFeedbackSequence()
    {
        if (reportFeedbackSequence != null)
        {
            reportFeedbackSequence.Kill();
            reportFeedbackSequence = null;
        }

        isRevealingReportFeedback = false;
    }

    private bool ReportReferencesAssigned()
    {
        return reportOverlay != null &&
               submitReportButton != null &&
               cancelReportButton != null &&
               spoofedAddressButton != null &&
               spoofedAddressCheckMark != null &&
               suspiciousLinkButton != null &&
               suspiciousLinkCheckMark != null &&
               urgencyFearButton != null &&
               urgencyFearCheckMark != null &&
               badFileExtensionButton != null &&
               badFileExtensionCheckMark != null &&
               credentialsButton != null &&
               credentialsCheckMark != null;
    }

    private void OpenReport()
    {
        if (Busy ||
            mailSelectedController == null ||
            !mailSelectedController.CanDecide)
        {
            return;
        }

        if (!ReportReferencesAssigned())
        {
            Debug.LogError(
                "Assign the report overlay, submit/cancel buttons, " +
                "and all five checklist buttons and checkmarks.",
                this);
            return;
        }

        ResetChecklist();
        mailSelectedController.SetReportMode(true);
        SetReportVisible(true);
    }

    private void SubmitReport()
    {
        if (!ReportOpen ||
            Busy ||
            mailSelectedController == null ||
            !mailSelectedController.CanDecide)
        {
            return;
        }

        // Copy before clearing the UI selection.
        var flags = new List<MailRedFlag>(selectedFlags);
        MailData currentMail = mailSelectedController.CurrentMail;

        // Legitimate emails (false reports) skip the checklist reveal and go straight to the Boss sequence.
        if (currentMail == null || !currentMail.IsScam)
        {
            FinalizeReportSubmission(flags);
            return;
        }

        PlayReportFeedbackSequence(currentMail, flags);
    }

    private void PlayReportFeedbackSequence(MailData mail, List<MailRedFlag> submittedFlags)
    {
        KillFeedbackSequence();
        ResetFlagVisuals();

        var expectedFlags = new HashSet<MailRedFlag>(mail.CorrectRedFlags);
        var chosenFlags = new HashSet<MailRedFlag>(submittedFlags);

        isRevealingReportFeedback = true;

        if (submitReportButton != null)
            submitReportButton.interactable = false;

        if (cancelReportButton != null)
            cancelReportButton.interactable = false;

        reportFeedbackSequence = DOTween.Sequence();
        float insertTime = 0f;
        int animatedRows = 0;

        foreach (MailRedFlag flag in ChecklistOrder)
        {
            bool wasSelected = chosenFlags.Contains(flag);
            bool isExpected = expectedFlags.Contains(flag);

            if (!flagVisuals.TryGetValue(flag, out FlagVisualSnapshot snapshot))
                continue;

            bool isCorrect = (wasSelected == isExpected);
            bool isWrong = wasSelected && !isExpected;

            Color targetColor = isCorrect
                ? correctFlagColor
                : (isWrong ? wrongFlagColor : missedFlagColor);

            if (snapshot.TargetGraphic != null)
            {
                reportFeedbackSequence.Insert(
                    insertTime,
                    snapshot.TargetGraphic.DOColor(targetColor, 0.18f));
            }

            if (snapshot.Rect != null)
            {
                if (isWrong)
                {
                    reportFeedbackSequence.Insert(
                        insertTime,
                        snapshot.Rect.DOPunchRotation(new Vector3(0f, 0f, 5f), 0.28f, 12, 1f));
                }
                else
                {
                    float punchStrength = isCorrect ? 0.10f : 0.08f;
                    reportFeedbackSequence.Insert(
                        insertTime,
                        snapshot.Rect.DOPunchScale(Vector3.one * punchStrength, 0.24f, 6, 0.5f));
                }
            }

            insertTime += revealStaggerDelay;
            animatedRows++;
        }

        if (animatedRows == 0)
        {
            isRevealingReportFeedback = false;
            FinalizeReportSubmission(submittedFlags);
            return;
        }

        reportFeedbackSequence.AppendInterval(feedbackHoldDuration);
        reportFeedbackSequence.OnComplete(() => {
            reportFeedbackSequence = null;
            isRevealingReportFeedback = false;
            FinalizeReportSubmission(submittedFlags);
        });
    }

    private void FinalizeReportSubmission(List<MailRedFlag> flags)
    {
        SetReportVisible(false);

        bool submitted = mailSelectedController != null &&
                         mailSelectedController.SubmitReport(flags);

        if (mailSelectedController != null)
            mailSelectedController.SetReportMode(false);

        ResetChecklist();

        if (!submitted)
        {
            Debug.LogWarning(
                "Report was not submitted. The email may already be " +
                "resolved, inactive, or blocked by another sequence.",
                this);
        }
    }

    private void CancelReport()
    {
        KillFeedbackSequence();

        if (mailSelectedController != null)
            mailSelectedController.SetReportMode(false);

        ResetChecklist();
        SetReportVisible(false);
    }

    private void SetReportVisible(bool visible)
    {
        if (reportOverlay != null)
            reportOverlay.SetActive(visible);
    }

    public void OpenHome()
    {
        if (Busy)
            return;

        CancelReport();

        if (mailSelectedController != null)
            mailSelectedController.ClearSelection();

        Show(MailState.Home);
    }

    public void OpenInbox()
    {
        if (Busy)
            return;

        CancelReport();

        if (mailSelectedController != null)
            mailSelectedController.ClearSelection();

        Show(MailState.InboxList);
    }

    public void OpenEmailReadView(MailData mail)
    {
        CancelReport();
        Show(MailState.ReadingInbox);
    }

    private void OnMailFinished(MailData finished)
    {
        OpenInbox();
    }

    private void Back()
    {
        if (Busy)
            return;

        if (ReportOpen)
        {
            CancelReport();
            return;
        }

        if (currentState == MailState.ReadingInbox)
            OpenInbox();
        else
            OpenHome();
    }

    private void Show(MailState state)
    {
        currentState = state;

        if (leftContainer != null)
            leftContainer.SetActive(true);

        if (emailListPanel != null)
            emailListPanel.SetActive(state == MailState.InboxList);

        if (emailPanel != null)
            emailPanel.SetActive(state == MailState.ReadingInbox);

        if (backButton != null)
            backButton.gameObject.SetActive(state != MailState.Home);
    }

    private void CloseMailWindow()
    {
        if (Busy ||
            mailSelectedController == null ||
            mailSelectedController.ComputerController == null)
        {
            return;
        }

        CancelReport();
        mailSelectedController.ComputerController.OnMailButton();
    }
}