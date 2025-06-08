using System;
using UnityEngine;

public class SpotButtonHandler : MonoBehaviour
{
    public string spotId; // "lake_01" °°Àº ID

    public void OnClick()
    {
        MapUIManager.Instance.OnSpotSelected(spotId);
    }
}