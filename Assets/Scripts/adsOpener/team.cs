using UnityEngine;

public class team : MonoBehaviour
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
