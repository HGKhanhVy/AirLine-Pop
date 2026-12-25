using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AirlinePop.SingleLine.Unity.EditorTools
{
    /// <summary>
    /// Stops a release build whose AdMob IDs are missing or still Google's test ones: it
    /// would earn nothing, and hints would run out with no ad to bring them back.
    /// Development builds pass, since they only ever use test ads.
    /// </summary>
    public sealed class AdsReleaseCheck : IPreprocessBuildWithReport
    {
        // Ahead of the plugin's own steps, which start at -1.
        public int callbackOrder => -100;

        public void OnPreprocessBuild(BuildReport report)
        {
            bool isIos = report.summary.platform == BuildTarget.iOS;
            bool isDevelopment = (report.summary.options & BuildOptions.Development) != 0;

            if (isDevelopment || (!isIos && report.summary.platform != BuildTarget.Android))
            {
                return;
            }

            List<string> problems = FindProblems(isIos);

            if (problems.Count > 0)
            {
                throw new BuildFailedException("Release build stopped, AdMob is not set up:\n- " + string.Join("\n- ", problems));
            }
        }

        public static List<string> FindProblems(bool isIos)
        {
            var problems = new List<string>();
            var config = AssetDatabase.LoadAssetAtPath<AdsConfigSO>(AdsInstaller.ConfigPath);
            var plugin = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AdsInstaller.PluginSettingsPath);

            if (config == null || plugin == null)
            {
                problems.Add("Run Tools/AirLine Pop/Install Ads first.");
                return problems;
            }

            string platform = isIos ? "iOS " : "Android ";
            AdUnitIds units = isIos ? config.Ios : config.Android;
            string appId = new SerializedObject(plugin).FindProperty(isIos ? "adMobIOSAppId" : "adMobAndroidAppId").stringValue;
            Check(problems, platform + "app ID in " + AdsInstaller.PluginSettingsPath, appId);
            Check(problems, platform + "banner unit in " + AdsInstaller.ConfigPath, units.Banner);
            Check(problems, platform + "rewarded unit in " + AdsInstaller.ConfigPath, units.Rewarded);
            return problems;
        }

        private static void Check(List<string> problems, string name, string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                problems.Add(name + " is empty.");
            }
            else if (id.Contains(AdMobTestIds.Publisher))
            {
                problems.Add(name + " is still Google's test ID.");
            }
        }
    }
}
