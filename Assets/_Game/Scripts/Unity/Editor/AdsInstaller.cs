using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AirlinePop.SingleLine.Unity.EditorTools
{
    /// <summary>
    /// Puts ads into the game: the config, the plugin's own settings, the service on the app
    /// root, and the pieces on the HUD and in Home's settings. Safe to rerun; IDs already
    /// filled in are kept.
    /// </summary>
    public static class AdsInstaller
    {
        public const string ConfigPath = "Assets/_Game/Config/AdsConfig.asset";
        public const string PluginSettingsPath = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";

        private const string AppRootPath = "Assets/_Game/Prefabs/AppRoot.prefab";
        private const string HomeScenePath = "Assets/_Game/Scenes/Home.unity";
        private const string ServiceName = "Ads";

        // Shown by iOS under its tracking question.
        private const string TrackingReason = "This lets us show you ads that are more relevant to you.";

        [MenuItem("Tools/AirLine Pop/Install Ads")]
        public static void InstallFromMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.Log(Install());
            }
        }

        public static string Install()
        {
            LocalizationInstaller.Install();
            FillPluginSettings();
            InstallService(LoadOrCreateConfig());
            InstallHud();
            InstallPrivacyButton();
            AssetDatabase.SaveAssets();
            return "Ads installed. Real AdMob IDs go in " + ConfigPath + " and " + PluginSettingsPath + ".";
        }

        private static AdsConfigSO LoadOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<AdsConfigSO>(ConfigPath);

            if (config == null)
            {
                config = ScriptableObject.CreateInstance<AdsConfigSO>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            return config;
        }

        /// <summary>
        /// The plugin refuses to build without app IDs, so Google's test ones stand in until
        /// the real ones exist; <see cref="AdsReleaseCheck"/> stops them reaching a release.
        /// </summary>
        private static void FillPluginSettings()
        {
            var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(PluginSettingsPath);

            if (asset == null)
            {
                // The plugin keeps the type to itself, so it is made by name.
                Type type = Type.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings, GoogleMobileAds.Editor", true);
                AssetWriter.EnsureFolder("Assets/GoogleMobileAds/Resources");
                asset = ScriptableObject.CreateInstance(type);
                AssetDatabase.CreateAsset(asset, PluginSettingsPath);
            }

            var data = new SerializedObject(asset);
            FillIfEmpty(data, "adMobAndroidAppId", AdMobTestIds.AndroidAppId);
            FillIfEmpty(data, "adMobIOSAppId", AdMobTestIds.IosAppId);
            FillIfEmpty(data, "userTrackingUsageDescription", TrackingReason);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void FillIfEmpty(SerializedObject data, string property, string value)
        {
            SerializedProperty field = data.FindProperty(property);

            if (string.IsNullOrWhiteSpace(field.stringValue))
            {
                field.stringValue = value;
            }
        }

        private static void InstallService(AdsConfigSO config)
        {
            EditPrefab(AppRootPath, root =>
            {
                Transform holder = root.transform.Find(ServiceName);

                if (holder == null)
                {
                    holder = new GameObject(ServiceName).transform;
                    holder.SetParent(root.transform, false);
                }

                AdsService service = holder.GetComponent<AdsService>();

                if (service == null)
                {
                    service = holder.gameObject.AddComponent<AdsService>();
                }

                service.EditorLink(config);
            });
        }

        private static void InstallHud()
        {
            EditPrefab(GameplayHudBuilder.PrefabPath, AdsUiBuilder.BuildHud);
        }

        private static void InstallPrivacyButton()
        {
            Scene scene = EditorSceneManager.OpenScene(HomeScenePath, OpenSceneMode.Single);

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                SettingsPanelView settings = root.GetComponentInChildren<SettingsPanelView>(true);

                if (settings != null)
                {
                    AdsUiBuilder.BuildPrivacyButton((RectTransform)settings.transform.Find("SettingsPanel/Safe/Fit/Card"));
                    EditorSceneManager.SaveScene(scene);
                    return;
                }
            }

            Debug.LogWarning("No SettingsPanelView in " + HomeScenePath + "; ad privacy button not added.");
        }

        private static void EditPrefab(string path, Action<GameObject> edit)
        {
            GameObject contents = PrefabUtility.LoadPrefabContents(path);

            try
            {
                edit(contents);
                PrefabUtility.SaveAsPrefabAsset(contents, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
            }
        }
    }
}
