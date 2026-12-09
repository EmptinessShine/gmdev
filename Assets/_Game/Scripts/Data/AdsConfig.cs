using UnityEngine;

namespace TD.Data
{
    [CreateAssetMenu(fileName = "AdsConfig", menuName = "CoreCraft/Ads Config")]
    public class AdsConfig : ScriptableObject
    {
        [Header("Google AdMob Official Test IDs (Android)")]
        public string androidAppId = "ca-app-pub-3940256099942544~3347511713";
        public string bannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
        public string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
        public string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";

        [Header("Test Mode & Tuning")]
        public bool testMode = true;
        public float interstitialCooldownSeconds = 30f;
        public int rewardOreAmount = 100;
        public int rewardReviveHp = 5;
        public string privacyPolicyUrl = "https://rasul-corecraft.github.io/privacy-policy.html";
    }
}
