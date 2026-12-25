using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AirlinePop.SingleLine.Unity.EditorTools
{
    /// <summary>
    /// The pieces ads add to the screens: the count on the Hint button, the popup that offers
    /// more hints, the win card's offer to double the coins, the room for the banner, and the
    /// privacy button in Home's settings. Each piece replaces its earlier self, so the
    /// builders and <see cref="AdsInstaller"/> can both run it as often as they like.
    /// </summary>
    public static class AdsUiBuilder
    {
        private const string EconomyPath = "Assets/_Game/Config/EconomyConfig.asset";

        /// <summary>Adds everything to a HUD made by <see cref="GameplayHudBuilder"/>.</summary>
        public static void BuildHud(GameObject root)
        {
            Transform canvas = root.transform.Find("Canvas");
            Transform safe = canvas.Find("SafeArea");
            Transform bottomBar = safe.Find("BottomBar");
            GameplayHud hud = canvas.GetComponent<GameplayHud>();
            PauseController pause = root.GetComponent<PauseController>();

            HintAllowancePresenter hints = GetOrAdd<HintAllowancePresenter>(root);
            hints.EditorLink(hud, BuildHintOffer(canvas), pause, BuildHintBadge(bottomBar.Find("HintButton")));

            WinDoubleOffer offer = GetOrAdd<WinDoubleOffer>(root);
            offer.EditorLink(BuildDoubleButton(canvas.Find("WinPanel/Safe/Fit/Card")));
            root.GetComponent<WinSequenceController>().EditorLinkOffer(offer);

            BannerAdPresenter banner = GetOrAdd<BannerAdPresenter>(root);
            banner.EditorLink(canvas.GetComponent<Canvas>(), canvas.GetComponent<HudInsetReporter>(),
                new[] { (RectTransform)bottomBar, (RectTransform)safe.Find("HintLabel") });

            root.GetComponent<GameplayHudBootstrap>().EditorLinkAds(
                AssetDatabase.LoadAssetAtPath<EconomyConfigSO>(EconomyPath), hints, offer, banner);
        }

        /// <summary>Under the settings card rather than on it, since most players never see it.</summary>
        public static void BuildPrivacyButton(RectTransform card)
        {
            RemoveOld(card, "AdPrivacy");
            RectTransform holder = UiBuilder.Rect("AdPrivacy", card);
            UiBuilder.Place(holder, new Vector2(0.5f, 0f), new Vector2(0f, -130f), new Vector2(560f, 104f));
            Button button = UiBuilder.Button("Button", holder, "btn_sky", new Vector2(560f, 104f));
            TMP_Text label = UiBuilder.Text("Label", button.transform, "ads.privacy", 42f, true);
            FitLine(label, new Vector2(0f, 5f), new Vector2(500f, 80f));
            holder.gameObject.AddComponent<AdPrivacyButton>().EditorLink(button);
        }

        private static TMP_Text BuildHintBadge(Transform hintButton)
        {
            RemoveOld(hintButton, "HintBadge");
            Image badge = UiBuilder.Image("HintBadge", hintButton, "btn_round_cream", false);
            UiBuilder.Place(badge.rectTransform, new Vector2(1f, 1f), new Vector2(20f, 22f), new Vector2(76f, 76f));
            TMP_Text label = UiBuilder.Label("Count", badge.transform, "3", 42f, false);
            label.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiKitInstaller.TitleFontPath);
            UiBuilder.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(64f, 56f));
            label.enableAutoSizing = true;
            label.fontSizeMin = 24f;
            label.fontSizeMax = 42f;
            return label;
        }

        private static HintOfferView BuildHintOffer(Transform canvas)
        {
            RemoveOld(canvas, "HintOffer");
            RectTransform card = GameplayHudBuilder.Card("HintOffer", canvas, new Vector2(820f, 760f), out ModalPanel modal);

            // Under the pause card, which must still cover everything when the app comes back.
            modal.transform.SetSiblingIndex(canvas.Find("PausePanel").GetSiblingIndex());

            Image bulb = UiBuilder.Icon("Icon", card, "bulb", 110f);
            bulb.color = UiBuilder.IconBlue;
            UiBuilder.Place(bulb.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(110f, 110f));

            TMP_Text title = UiBuilder.Text("Title", card, "hintOffer.title", 76f, false);
            title.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiKitInstaller.TitleFontPath);
            UiBuilder.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(740f, 104f));

            TMP_Text body = UiBuilder.Label("Body", card, string.Empty, 42f, false);
            FitLine(body, Vector2.zero, new Vector2(740f, 130f));
            UiBuilder.Place(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -268f), new Vector2(740f, 130f));

            Button watch = GameplayHudBuilder.WideButton("WatchButton", card, "btn_orange", "hintOffer.watch", 190f, true);
            TMP_Text watchLabel = watch.GetComponentInChildren<TMP_Text>();
            FitLine(watchLabel, new Vector2(0f, 8f), new Vector2(540f, 120f));
            Button later = GameplayHudBuilder.WideButton("LaterButton", card, "btn_cream", "hintOffer.later", 36f, false);

            HintOfferView view = modal.gameObject.AddComponent<HintOfferView>();
            view.EditorLink(modal, body, watch, later);
            return view;
        }

        private static Button BuildDoubleButton(Transform card)
        {
            RemoveOld(card, "DoubleButton");
            var size = new Vector2(700f, 140f);
            Button button = UiBuilder.Button("DoubleButton", card, "btn_orange", size);
            UiBuilder.Place((RectTransform)button.transform, new Vector2(0.5f, 0f), new Vector2(0f, -164f), size);
            Image coin = UiBuilder.Icon("Coin", button.transform, "coin", 84f);
            UiBuilder.Place(coin.rectTransform, new Vector2(0f, 0.5f), new Vector2(30f, 5f), new Vector2(84f, 84f));
            TMP_Text label = UiBuilder.Text("Label", button.transform, "win.double", 46f, true);
            FitLine(label, new Vector2(44f, 7f), new Vector2(540f, 100f));
            button.gameObject.SetActive(false);
            return button;
        }

        // Vietnamese lines run longer than English; they shrink rather than spill.
        private static void FitLine(TMP_Text label, Vector2 position, Vector2 size)
        {
            UiBuilder.Place(label.rectTransform, new Vector2(0.5f, 0.5f), position, size);
            label.enableAutoSizing = true;
            label.fontSizeMax = label.fontSize;
            label.fontSizeMin = label.fontSize * 0.6f;
        }

        private static void RemoveOld(Transform parent, string name)
        {
            Transform old = parent.Find(name);

            if (old != null)
            {
                Object.DestroyImmediate(old.gameObject);
            }
        }

        private static T GetOrAdd<T>(GameObject owner) where T : Component
        {
            T component = owner.GetComponent<T>();
            return component != null ? component : owner.AddComponent<T>();
        }
    }
}
