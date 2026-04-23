using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using KhlaKhlok.Data;

namespace KhlaKhlok.Core
{
    /// <summary>
    /// Attached to each tile GameObject in the scene.
    /// Handles visual state, animations, and click input.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class Tile : MonoBehaviour, IPointerClickHandler
    {
        // ── Inspector ──────────────────────────────────────────────────────
        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image symbolImage;
        [SerializeField] private GameObject selectedHighlight;
        [SerializeField] private GameObject blockedOverlay;

        [Header("Animation")]
        [SerializeField] private float matchScaleDuration = 0.15f;
        [SerializeField] private float matchFadeDuration = 0.20f;
        [SerializeField] private float selectBounceDuration = 0.10f;
        [SerializeField] private AudioClip clickSfx;
        [SerializeField] private AudioClip matchSfx;

        // ── Runtime data ───────────────────────────────────────────────────
        public TilePosition GridPosition { get; private set; }
        public TileSymbol Symbol { get; private set; }
        public TileState State { get; private set; } = TileState.Blocked;

        private TileVisualsSO visuals;
        private Button button;
        private CanvasGroup canvasGroup;
        private AudioSource audioSource;

        // ── Initialise ─────────────────────────────────────────────────────
        public void Init(TilePosition pos, TileSymbol symbol, TileVisualsSO visuals)
        {
            GridPosition = pos;
            Symbol = symbol;
            this.visuals = visuals;

            button = GetComponent<Button>();
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            audioSource = GetComponent<AudioSource>();

            var sv = visuals.GetVisual(symbol);
            if (sv != null && symbolImage != null)
                symbolImage.sprite = sv.sprite;

            SetState(TileState.Blocked);
        }

        // ── State machine ──────────────────────────────────────────────────
        public void SetState(TileState newState)
        {
            State = newState;

            if (selectedHighlight != null)
                selectedHighlight.SetActive(newState == TileState.Selected);

            if (blockedOverlay != null)
                blockedOverlay.SetActive(newState == TileState.Blocked);

            if (backgroundImage != null && visuals != null)
            {
                backgroundImage.sprite = newState switch
                {
                    TileState.Selected => visuals.tileSelectedBackground,
                    TileState.Blocked => visuals.tileBlockedBackground,
                    _ => visuals.tileFreeBackground
                };
            }

            if (button != null)
                button.interactable = (newState == TileState.Free || newState == TileState.Selected);
        }

        // ── Input ──────────────────────────────────────────────────────────
        public void OnPointerClick(PointerEventData eventData)
        {
            if (State == TileState.Free || State == TileState.Selected)
            {
                PlaySfx(clickSfx);
                BoardManager.Instance.OnTileClicked(this);
            }
        }

        // ── Animations ─────────────────────────────────────────────────────
        public void PlaySelectAnimation()
        {
            StopAllCoroutines();
            StartCoroutine(BounceScale(1.08f, selectBounceDuration));
        }

        public void PlayMatchAnimation(System.Action onComplete)
        {
            StopAllCoroutines();
            PlaySfx(matchSfx);
            StartCoroutine(MatchSequence(onComplete));
        }

        public void PlayHintAnimation()
        {
            StopAllCoroutines();
            StartCoroutine(PulseGlow());
        }

        public void StopHintAnimation()
        {
            StopAllCoroutines();
            transform.localScale = Vector3.one;
        }

        private IEnumerator BounceScale(float target, float duration)
        {
            float t = 0;
            Vector3 start = Vector3.one;
            Vector3 peak = Vector3.one * target;
            while (t < duration)
            {
                transform.localScale = Vector3.Lerp(start, peak, t / duration);
                t += Time.deltaTime;
                yield return null;
            }
            t = 0;
            while (t < duration)
            {
                transform.localScale = Vector3.Lerp(peak, start, t / duration);
                t += Time.deltaTime;
                yield return null;
            }
            transform.localScale = Vector3.one;
        }

        private IEnumerator MatchSequence(System.Action onComplete)
        {
            // Scale up
            float t = 0;
            while (t < matchScaleDuration)
            {
                float s = Mathf.Lerp(1f, 1.2f, t / matchScaleDuration);
                transform.localScale = Vector3.one * s;
                t += Time.deltaTime;
                yield return null;
            }
            // Fade out
            t = 0;
            while (t < matchFadeDuration)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / matchFadeDuration);
                t += Time.deltaTime;
                yield return null;
            }
            canvasGroup.alpha = 0f;
            onComplete?.Invoke();
            gameObject.SetActive(false);
        }

        private IEnumerator PulseGlow()
        {
            while (true)
            {
                float t = 0;
                while (t < 0.5f)
                {
                    float s = Mathf.Lerp(1f, 1.06f, t / 0.5f);
                    transform.localScale = Vector3.one * s;
                    t += Time.deltaTime;
                    yield return null;
                }
                t = 0;
                while (t < 0.5f)
                {
                    float s = Mathf.Lerp(1.06f, 1f, t / 0.5f);
                    transform.localScale = Vector3.one * s;
                    t += Time.deltaTime;
                    yield return null;
                }
            }
        }

        private void PlaySfx(AudioClip clip)
        {
            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);
        }
    }


}

