using UnityEngine;

public class BlackScreen : MonoBehaviour
{
    public UIManager manager;
    public TeamSpritesHolder sprites;

    private void OnEnable()
    {
        manager.rightImg.sprite = sprites.bra_heads[manager.rightHeadIndex];
        manager.leftImg.sprite = sprites.bra_heads[manager.leftHeadIndex];

        manager.rightImg.SetNativeSize();
        manager.leftImg.SetNativeSize();

        manager.rightImg.transform.localScale = Vector3.one * 1.5f;
        manager.leftImg.transform.localScale = Vector3.one * 1.5f;
    }

}
