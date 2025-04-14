using System;
using UnityEngine;
using UnityEngine.UI;

public class SpotButtonHandler : MonoBehaviour
{
    public string spotId; // "lake_01" 같은 ID

    public void OnClick()
    {
        Debug.Log("눌렀는감?");
        MapUIManager.Instance.OnSpotSelected(spotId);
    }
}