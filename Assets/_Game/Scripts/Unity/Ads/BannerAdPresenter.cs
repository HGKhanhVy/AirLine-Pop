using UnityEngine;

namespace AirlinePop.SingleLine.Unity
{
    /// <summary>
    /// Shows the banner under the board and lifts the bottom bar clear of it. The room is
    /// made as a level opens and never during one, so an ad arriving late cannot move the
    /// board under the player's finger.
    /// </summary>
    public sealed class BannerAdPresenter : MonoBehaviour
    {
        // The daily flight carries no campaign number; it only opens to players past the start.
        private const int DailyFlightNumber = 0;

        [SerializeField] private Canvas canvas;
        [SerializeField] private HudInsetReporter insets;

        [Tooltip("What sits along the bottom edge and has to make room.")]
        [SerializeField] private RectTransform[] lifted;

        [Tooltip("Clear space between the banner and the buttons, against stray taps.")]
        [SerializeField, Min(0f)] private float gap = 24f;

        private Vector2[] restPositions;
        private IBannerAd banner;
        private int firstLevel;
        private int levelNumber = -1;

        public void Initialize(IBannerAd bannerAd, int firstBannerLevel)
        {
            banner = bannerAd;
            firstLevel = firstBannerLevel;
            Apply();
        }

        private void Awake()
        {
            restPositions = new Vector2[lifted.Length];

            for (int i = 0; i < lifted.Length; i++)
            {
                restPositions[i] = lifted[i].anchoredPosition;
            }
        }

        private void OnEnable()
        {
            GameplayEvents.OnLevelLoaded += LevelLoadedHandler;
        }

        private void OnDisable()
        {
            GameplayEvents.OnLevelLoaded -= LevelLoadedHandler;
            banner?.Hide();
        }

        private void LevelLoadedHandler(int number, string levelId, int difficulty, int totalCells)
        {
            levelNumber = number;
            Apply();
        }

        private void Apply()
        {
            if (banner == null || levelNumber < 0)
            {
                return;
            }

            bool isShown = banner.IsAvailable && (levelNumber == DailyFlightNumber || levelNumber >= firstLevel);
            Lift(isShown ? banner.HeightInPixels / canvas.scaleFactor + gap : 0f);

            if (isShown)
            {
                banner.Show();
            }
            else
            {
                banner.Hide();
            }
        }

        private void Lift(float height)
        {
            for (int i = 0; i < lifted.Length; i++)
            {
                lifted[i].anchoredPosition = restPositions[i] + new Vector2(0f, height);
            }

            insets.Refresh();
        }

#if UNITY_EDITOR
        public void EditorLink(Canvas linkedCanvas, HudInsetReporter linkedInsets, RectTransform[] linkedLifted)
        {
            canvas = linkedCanvas;
            insets = linkedInsets;
            lifted = linkedLifted;
        }
#endif
    }
}
