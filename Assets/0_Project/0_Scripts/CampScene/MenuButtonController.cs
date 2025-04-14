using UnityEngine;
using UnityEngine.UI;

public class MenuButtonController : MonoBehaviour
{
    public Button mapButton;
    public Button equipButton;
    public Button petButton;
    public Button aquariumButton;

    public CampSceneManager campSceneManager; // Âü°í

    void Start()
    {
        mapButton.onClick.AddListener(() => campSceneManager.OpenUI(campSceneManager.mapUI));
        equipButton.onClick.AddListener(() => campSceneManager.OpenUI(campSceneManager.equipmentCraftUI));
        petButton.onClick.AddListener(() => campSceneManager.OpenUI(campSceneManager.petSummonUI));
        aquariumButton.onClick.AddListener(() => campSceneManager.OpenUI(campSceneManager.aquariumUI));
    }
}
