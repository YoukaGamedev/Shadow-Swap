using UnityEngine;
using System.Collections;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Hazards
{
    // A narrow vent has two openings (child GameObjects, each with a VentOpening
    // component + trigger Collider2D). Pressing E while inside one opening
    // teleports the shadow to the OTHER opening, so the vent works both ways
    // (A -> B and B -> A).
    // "ventBlocker" is a separate solid collider (isTrigger = false) that
    // physically blocks both bodies from walking straight through the wall.
    public class NarrowVent : MonoBehaviour
    {
        [Header("Openings (assign VentOpening children)")]
        [SerializeField] private VentOpening openingA;
        [SerializeField] private VentOpening openingB;

        [Header("Shared")]
        [SerializeField] private Collider2D ventBlocker;
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [Tooltip("Brief busy state after teleporting (blocks re-interacting / re-highlights).")]
        [SerializeField] private float passThroughDuration = 0.35f;
        [SerializeField] private SpriteRenderer highlightRenderer;
        [SerializeField] private Color idleColor = Color.gray;
        [SerializeField] private Color highlightColor = Color.cyan;

        private bool _isOpen;
        private ShadowBodyController _shadowInA;
        private ShadowBodyController _shadowInB;

        private void Awake()
        {
            if (highlightRenderer != null)
                highlightRenderer.color = idleColor;

            if (openingA != null) openingA.Init(this);
            if (openingB != null) openingB.Init(this);

            SetPrompt(openingA, false);
            SetPrompt(openingB, false);
        }

        private void Update()
        {
            if (_isOpen)
                return;

            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
                return;

            if (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
                return;

            if (!Input.GetKeyDown(interactKey))
                return;

            if (_shadowInA != null)
                StartCoroutine(PassThroughRoutine(_shadowInA, openingB, fromA: true));
            else if (_shadowInB != null)
                StartCoroutine(PassThroughRoutine(_shadowInB, openingA, fromA: false));
        }

        private IEnumerator PassThroughRoutine(ShadowBodyController shadow, VentOpening destination, bool fromA)
        {
            _isOpen = true;

            SetPrompt(openingA, false);
            SetPrompt(openingB, false);

            if (highlightRenderer != null)
                highlightRenderer.color = highlightColor;

            // Briefly disable the blocker in case an opening sits close to it, so
            // the teleport doesn't leave the shadow stuck inside a solid wall.
            if (ventBlocker != null)
                ventBlocker.enabled = false;

            AudioManager.Instance?.PlayShadowWhisper();

            if (destination != null && shadow != null)
                shadow.Teleport(destination.transform.position);

            // Teleporting skips OnTriggerExit2D for the opening we left, so clear
            // that side's tracking immediately.
            if (fromA) _shadowInA = null;
            else _shadowInB = null;

            yield return new WaitForSeconds(passThroughDuration);

            if (ventBlocker != null)
                ventBlocker.enabled = true;

            _isOpen = false;

            bool occupied = _shadowInA != null || _shadowInB != null;
            if (highlightRenderer != null)
                highlightRenderer.color = occupied ? highlightColor : idleColor;
        }

        // Called by VentOpening children.
        public void OnShadowEnter(VentOpening opening, ShadowBodyController shadow)
        {
            if (opening == openingA) _shadowInA = shadow;
            else if (opening == openingB) _shadowInB = shadow;

            if (highlightRenderer != null)
                highlightRenderer.color = highlightColor;

            SetPrompt(opening, !_isOpen);
        }

        public void OnShadowExit(VentOpening opening, ShadowBodyController shadow)
        {
            if (opening == openingA && _shadowInA == shadow) _shadowInA = null;
            else if (opening == openingB && _shadowInB == shadow) _shadowInB = null;

            SetPrompt(opening, false);

            bool occupied = _shadowInA != null || _shadowInB != null;
            if (highlightRenderer != null)
                highlightRenderer.color = occupied ? highlightColor : idleColor;
        }

        private static void SetPrompt(VentOpening opening, bool visible)
        {
            if (opening != null)
                opening.SetPromptVisible(visible);
        }
    }
}