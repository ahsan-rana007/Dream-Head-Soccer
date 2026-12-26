using UnityEngine;

public class TeamsBoard : MonoBehaviour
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
