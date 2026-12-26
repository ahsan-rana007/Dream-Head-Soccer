using UnityEngine;

public class InGame : MonoBehaviour
{
    private void OnEnable()
    {
        AdsManager.intance.LoadBannerAd();
    }

    private void OnDisable()
    {
        AdsManager.intance.DestroyBannerAd();
    }
}
