using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpotInfo
{
    public string id;               // 고유 ID (예: "lake_01")
    public string spotName;         // UI에 표시할 이름
    public string description;      // 설명 텍스트
    public string sceneToLoad;      // 이동할 씬 이름
    public Sprite spotImage;        // UI에 사용할 이미지
}

[CreateAssetMenu(fileName = "SpotInfoDB", menuName = "Map/SpotInfoDB")]
public class SpotInfoDatabase : ScriptableObject
{
    public List<SpotInfo> spotInfos;

    public SpotInfo GetSpotInfoById(string id)
    {
        return spotInfos.Find(info => info.id == id);
    }
}
