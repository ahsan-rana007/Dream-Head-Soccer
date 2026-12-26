using UnityEngine;

public class GameEndAd : MonoBehaviour
{
    private void OnEnable()
    {
        AdsManager.intance.showInterstitialAd();
    }
}
