using UnityEngine;

public class DestroyEffect : MonoBehaviour
{
    public void DestroyObj()
    {
        GameObject.Destroy(this.gameObject);
    }
}
