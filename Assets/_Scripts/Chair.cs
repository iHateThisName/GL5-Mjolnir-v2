using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets._Scripts
{
    public class Chair : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform sitPosition;
        [SerializeField] private CinemachineCamera lockedCamera;
        public Vector3 playerStandPosition;
        public Quaternion playerRotation;

        public UnityEvent onPlayerSatDown;
        [SerializeField] private BoxCollider boxCollider;
        [SerializeField] private BoxCollider boxCollider2;

        public static Chair ActiveChair { get; private set; }

        [SerializeField] private string hoverText = "Sit Down";
        private bool isOccupied;

        public string HoverText() => this.isOccupied ? string.Empty : this.hoverText;

        public void SetOccupied(bool occupied)
        {
            this.isOccupied = occupied;
        }

        private void Start()
        {
            ActiveChair = null;
        }

        public async void Interact(GameObject interactor)
        {
            if (this.isOccupied || GameManager.Instance.CurrentPlayerState != EnumPlayerState.Walking) return;
            Chair.ActiveChair = this;

            // Disable the box colliders
            this.boxCollider.enabled = false;
            if (this.boxCollider2 != null)
            {
                this.boxCollider2.enabled = false;
            }

            CinemachineBrain cameraBrain = Camera.main.GetComponent<CinemachineBrain>();

            this.playerStandPosition = interactor.transform.root.position;
            this.playerRotation = interactor.transform.root.rotation;

            this.lockedCamera.gameObject.SetActive(true);
            GameManager.Instance.CurrentPlayerState = EnumPlayerState.Sitting;

            await Awaitable.NextFrameAsync();

            while (cameraBrain.IsBlending)
            {
                await Awaitable.NextFrameAsync();
            }

            if (GameManager.Instance.CurrentPlayerState != EnumPlayerState.Sitting) return;

            GameManager.Instance.TeleportPlayer(this.sitPosition.position, this.sitPosition.rotation);

            onPlayerSatDown?.Invoke();
        }

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (GameManager.Instance.CurrentPlayerState == EnumPlayerState.Sitting)
                {
                    StandUp();
                }
            }
        }

        public void StandUp()
        {
            if (GameManager.Instance.CurrentPlayerState != EnumPlayerState.Sitting) return;
            if (Chair.ActiveChair != this) return;

            Chair.ActiveChair = null;

            GameManager.Instance.TeleportPlayer(this.playerStandPosition, this.playerRotation);
            this.lockedCamera.gameObject.SetActive(false);
            GameManager.Instance.SetPlayerState(EnumPlayerState.Walking);

            this.boxCollider.enabled = true;
            if (this.boxCollider2 != null)
            {
                this.boxCollider2.enabled = true;
            }
        }
    }
}