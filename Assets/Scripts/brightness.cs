using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class brightness : MonoBehaviour
{
    public Image targetImage;
    public float var;
    public void Start()
    {
        var = 1;
        targetImage = GetComponent<Image>();
    }
    void Update()
    {
        Color imageColor = targetImage.color;
        imageColor.r = var;
        imageColor.g = var;
        imageColor.b = var;
        targetImage.color = imageColor;
    }
    public void SetBrightness (float brightness)
    {
        var= brightness;
    }
}
