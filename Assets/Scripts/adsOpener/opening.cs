using UnityEngine;

public class opening : MonoBehaviour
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
