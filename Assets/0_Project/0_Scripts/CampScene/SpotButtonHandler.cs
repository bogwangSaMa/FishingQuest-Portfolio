using System;
using UnityEngine;
using UnityEngine.UI;

public class SpotButtonHandler : MonoBehaviour
{
    public string spotId; // "lake_01" °°Àº ID

    public void OnClick()
    {
        MapUIManager.Instance.OnSpotSelected(spotId);
    }
}