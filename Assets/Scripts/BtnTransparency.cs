using UnityEngine;
using UnityEngine.UI;

public class BtnTransparency : MonoBehaviour
{
    void Start()
    {
        GetComponent<Image>().alphaHitTestMinimumThreshold = 0.5f;
    }
}