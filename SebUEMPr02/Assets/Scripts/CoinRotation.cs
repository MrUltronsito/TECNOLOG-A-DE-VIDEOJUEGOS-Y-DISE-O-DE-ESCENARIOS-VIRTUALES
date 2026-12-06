using UnityEngine;

public class CoinRotation : MonoBehaviour
{
    public float xAngle, yAngle, zAngle;
    public GameObject coin;
    void Update()
    {
        coin.transform.Rotate(xAngle, yAngle, zAngle);
    }
}
