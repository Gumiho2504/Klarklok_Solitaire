using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using KhlaKhlok.Data;
using KhlaKhlok.Managers;

namespace KhlaKhlok.Core
{
    [RequireComponent(typeof(Button), typeof(CanvasGroup))]
    public class Tile : MonoBehaviour, IPointerClickHandler
    {
        // ── Inspector ──────────────────────────────────────────────────
        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image symbolImage;
        [SerializeField] private GameObject selectedHighlight;
        [SerializeField] private GameObject blockedOverlay;
        [SerializeField] private GameObject hintGlow;

        [Header("Animation")]
        [SerializeField] private float selectBounceDuration = 0.10f;
        [SerializeField] private float matchScaleDuration = 0.15f;
        [SerializeField] private float matchFadeDuration = 0.20f;
        [SerializeField] private float hintPulsePeriod = 0.50f;

        [Header("Audio")]
        [SerializeField] private AudioClip clickSfx;
        [SerializeField] private AudioClip matchSfx;

        // ── Properties ─────────────────────────────────────────────────
        public TilePosition GridPosition { get; private set; }
        public TileSymbol Symbol { get; private set; }
        public TileState State { get; private set; } = TileState.Blocked;
        public bool IsClassic { get; private set; }

        // ── Private ────────────────────────────────────────────────────
        private TileVisualsSO visuals;
        private Button button;
        private CanvasGroup canvasGroup;
        private AudioSource audioSource;

        // ── Init ───────────────────────────────────────────────────────
        public void Init(TilePosition pos, TileSymbol symbol,
                         TileVisualsSO vis, bool classicMode = false)
        {
            GridPosition = pos;
            Symbol = symbol;
            visuals = vis;
            IsClassic = classicMode;

            button = GetComponent<Button>();
            canvasGroup = GetComponent<CanvasGroup>();
            audioSource = GetComponent<AudioSource>();

            var sv = vis.GetVisual(symbol, IsClassic);
            if (sv != null && symbolImage != null)
                symbolImage.sprite = sv.sprite;

            SetState(TileState.Blocked);
        }

        public void SetSymbol(TileSymbol newSymbol)
        {
            Symbol = newSymbol;
            var sv = visuals?.GetVisual(newSymbol, IsClassic);
            if (sv != null && symbolImage != null)
                symbolImage.sprite = sv.sprite;
        }

        // ── State ──────────────────────────────────────────────────────
        public void SetState(TileState newState)
        {
            State = newState;

            if (selectedHighlight != null)
                selectedHighlight.SetActive(newState == TileState.Selected);

            if (blockedOverlay != null)
                blockedOverlay.SetActive(newState == TileState.Blocked);

            if (backgroundImage != null && visuals != null)
                backgroundImage.sprite = visuals.GetBackground(newState, IsClassic);

            if (button != null)
                button.interactable = newState == TileState.Free ||
                                      newState == TileState.Selected;
        }

        // ── Input ──────────────────────────────────────────────────────
        public void OnPointerClick(PointerEventData _)
        {
            if (State != TileState.Free && State != TileState.Selected) return;
            PlaySfx(clickSfx);
            BoardManager.Instance?.OnTileClicked(this);
        }

        // ── Animations ─────────────────────────────────────────────────
        public void PlaySelectAnimation()
        {
            StopAllCoroutines();
            StartCoroutine(Bounce(1.08f, selectBounceDuration));
        }

        public void PlayMatchAnimation(System.Action onComplete)
        {
            StopAllCoroutines();
            PlaySfx(matchSfx);
            StartCoroutine(MatchAnim(onComplete));
        }

        public void PlayHintAnimation()
        {
            StopAllCoroutines();
            if (hintGlow != null) hintGlow.SetActive(true);
            StartCoroutine(HintPulse());
        }

        public void StopHintAnimation()
        {
            StopAllCoroutines();
            if (hintGlow != null) hintGlow.SetActive(false);
            transform.localScale = Vector3.one;
        }

        private IEnumerator Bounce(float peak, float dur)
        {
            yield return ScaleTo(peak, dur);
            yield return ScaleTo(1f, dur);
        }

        private IEnumerator MatchAnim(System.Action onComplete)
        {
            yield return ScaleTo(1.2f, matchScaleDuration);
            float t = 0;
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

        private IEnumerator HintPulse()
        {
            while (true)
            {
                yield return ScaleTo(1.06f, hintPulsePeriod);
                yield return ScaleTo(1.00f, hintPulsePeriod);
            }
        }

        private IEnumerator ScaleTo(float target, float dur)
        {
            Vector3 start = transform.localScale;
            Vector3 end = Vector3.one * target;
            float t = 0;
            while (t < dur)
            {
                transform.localScale = Vector3.Lerp(start, end, t / dur);
                t += Time.deltaTime;
                yield return null;
            }
            transform.localScale = end;
        }

        private void PlaySfx(AudioClip clip)
        {
            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);
        }
    }
}
