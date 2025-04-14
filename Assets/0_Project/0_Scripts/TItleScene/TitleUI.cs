using UnityEngine;

public class TitleUI : MonoBehaviour
{
    public void OnStartGame()
    {
        Debug.Log("게임 시작!");
        GameObject.Find("SceneManager").GetComponent<SceneManagerEx>().LoadScene("CampScene");
    }
}
