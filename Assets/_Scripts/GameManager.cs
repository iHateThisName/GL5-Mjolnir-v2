using Assets._Scripts;
using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager> {
    protected override bool IsPersistent => true;
    [Header("Grade Sprites")]
    [field: SerializeField] public Sprite GradeS { get; private set; }
    [field: SerializeField] public Sprite GradeA { get; private set; }
    [field: SerializeField] public Sprite GradeB { get; private set; }
    [field: SerializeField] public Sprite GradeC { get; private set; }
    [SerializeField] private EnumPlayerState startingPlayerState = EnumPlayerState.Intro;
    private EnumPlayerState currentPlayerState = EnumPlayerState.None;

    public EnumPlayerState CurrentPlayerState {
        get => this.currentPlayerState;
        set => SetPlayerState(value);
    }

    [SerializeField, Range(1, 50)] private float lookSensitivity = 2f;

    [field: SerializeField] public SummaryDTO Day01 { get; private set; } = null;
    [field: SerializeField] public SummaryDTO Day02 { get; private set; } = null;
    [field: SerializeField] public SummaryDTO Day03 { get; private set; } = null;
    public float LookSensitivity {
        get => this.lookSensitivity;
        set => SetLookSensitivity(value);
    }

    private void Start() {
        this.CurrentPlayerState = this.startingPlayerState;
        SetLookSensitivity(this.LookSensitivity);
        Cursor.visible = false;
    }

    public void TeleportPlayer(Vector3 position, Quaternion rotation) {
        // Get the player's CharacterController refrence.
        CharacterController playerController = PlayerRefrenceProvider.Instance.PlayerCharacterController;

        // Disable the CharacterController to avoid collision issues during teleportation.
        playerController.enabled = false;

        // Set the player's position and rotation to the specified values.
        playerController.transform.SetPositionAndRotation(position, rotation);

        // Re-enable the CharacterController after teleportation.
        playerController.enabled = true;
    }

    public void SetPlayerState(EnumPlayerState newState) {
        if (newState == this.currentPlayerState) return;

        if (newState != EnumPlayerState.None) {
            PlayerRefrenceProvider.Instance.PlayerCrosshair.gameObject.SetActive(newState != EnumPlayerState.Cutscene);
        }

        switch (newState) {
            case EnumPlayerState.None:
                return;

            case EnumPlayerState.Walking:
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                PlayerRefrenceProvider.Instance.PlayerWalkCamera.gameObject.SetActive(true);
                Helper.EnableCameraRotation(PlayerRefrenceProvider.Instance.PlayerWalkCamera);
                PlayerRefrenceProvider.Instance.PlayerCrosshair.enabled = true;
                break;

            case EnumPlayerState.Sitting:
                Cursor.lockState = CursorLockMode.None;
                //Cursor.visible = true;
                PlayerRefrenceProvider.Instance.PlayerWalkCamera.gameObject.SetActive(false);
                PlayerRefrenceProvider.Instance.PlayerCrosshair.enabled = false;
                break;

            case EnumPlayerState.Dialogue:
                Cursor.lockState = CursorLockMode.None;
                //Cursor.visible = true;
                PlayerRefrenceProvider.Instance.PlayerCrosshair.enabled = false;

                if (PlayerRefrenceProvider.Instance.PlayerWalkCamera != null) {
                    Helper.DisableCameraRotation(PlayerRefrenceProvider.Instance.PlayerWalkCamera);
                }
                break;

            case EnumPlayerState.Cutscene:
                Cursor.lockState = CursorLockMode.Locked;
                //Cursor.visible = false;
                Helper.DisableCameraRotation(PlayerRefrenceProvider.Instance.PlayerWalkCamera);
                break;

            case EnumPlayerState.Intro:
                Cursor.lockState = CursorLockMode.None;
                //Cursor.visible = true;
                PlayerRefrenceProvider.Instance.PlayerWalkCamera.gameObject.SetActive(true);
                PlayerRefrenceProvider.Instance.PlayerCrosshair.enabled = false;
                break;

            case EnumPlayerState.Summary:
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = false;
                PlayerRefrenceProvider.Instance.PlayerCrosshair.enabled = false;
                Helper.DisableCameraRotation(PlayerRefrenceProvider.Instance.PlayerWalkCamera);
                break;

            default:
                Debug.LogError($"Unknown player state: {newState}");
                break;
        }

        this.currentPlayerState = newState;
    }

    public void SetPlayerStateToPreviouseState() {
        // By bypassing state history entirely, we prevent spam-clicking bugs.
        // We use physical reality as the source of truth for our base gameplay states:
        if (Chair.ActiveChair != null) {
            this.SetPlayerState(EnumPlayerState.Sitting);
        } else {
            this.SetPlayerState(EnumPlayerState.Walking);
        }
    }

    public void SetLookSensitivity(float newSensitivity) {
        CinemachineInputAxisController axisController = PlayerRefrenceProvider.instance.PlayerWalkCamera.GetComponent<CinemachineInputAxisController>();
        if (axisController == null) return;
        string xLookName = "Look X (Pan)";
        string yLookName = "Look Y (Tilt)";

        foreach (var componment in axisController.Controllers) {
            if (componment.Name == xLookName) {
                componment.Input.Gain = newSensitivity;

            } else if (componment.Name == yLookName) {
                componment.Input.Gain = -newSensitivity;

            }
        }
        this.lookSensitivity = newSensitivity;
    }

    public bool GetSceneSummary(out SummaryDTO dto) {
        GameSceneManager scenenManager = GameSceneManager.Instance;
        if (scenenManager.CurrentScene == scenenManager.levelOneScene) {
            dto = this.Day01;
            return true;

        } else if (scenenManager.CurrentScene == scenenManager.levelTwoScene) {
            dto = this.Day02;
            return true;

        } else if (scenenManager.CurrentScene == scenenManager.levelThreeScene) {
            dto = this.Day03;
            return true;

        } else {
            dto = null;
            return false;
        }

    }

    public void SetSummary(SummaryDTO summaryDTO) {
        //GameSceneManager scenenManager = GameSceneManager.Instance;
        //if (scenenManager.CurrentScene == scenenManager.levelOneScene) {
        //    if (Day01?.highestGrade < summaryDTO.highestGrade) {
        //        Day01 = summaryDTO;
        //    }

        //} else if (scenenManager.CurrentScene == scenenManager.levelTwoScene) {
        //    if (Day02?.highestGrade < summaryDTO.highestGrade) {
        //        Day02 = summaryDTO;
        //    }

        //} else if (scenenManager.CurrentScene == scenenManager.levelThreeScene) {
        //    if (Day03?.highestGrade < summaryDTO.highestGrade) {
        //        Day03 = summaryDTO;
        //    }
        //}

        if (SceneManager.GetActiveScene().name.Contains("Day1")) {
            if (Day01?.highestGrade < summaryDTO.highestGrade) {
                Day01 = summaryDTO;
            }

        } else if (SceneManager.GetActiveScene().name.Contains("Day2")) {
            if (Day02?.highestGrade < summaryDTO.highestGrade) {
                Day02 = summaryDTO;
            }

        } else if (SceneManager.GetActiveScene().name.Contains("Day3")) {
            if (Day03?.highestGrade < summaryDTO.highestGrade) {
                Day03 = summaryDTO;
            }
        }
    }

    public Sprite GetGradeStamp(GradeEnum grade) {
        return grade switch {
            GradeEnum.S => this.GradeS,
            GradeEnum.A => this.GradeA,
            GradeEnum.B => this.GradeB,
            GradeEnum.C => this.GradeC,
            _ => this.GradeC,
        };
    }
}

public enum EnumPlayerState { None = 0, Walking = 1, Sitting = 2, Intro = 3, Dialogue = 4, Cutscene = 5, Summary = 6 }
public enum EnumDifficulty { None = 0, Easy = 1, Medium = 2, Hard = 3, };
[System.Serializable] public enum CommunicationTypeEnum : int { None = 0, Company = 1, Personal = 2, Spam = 3, Scam = 4, }