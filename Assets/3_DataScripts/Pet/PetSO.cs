using UnityEngine;

[CreateAssetMenu(menuName = "Pet/Pet")]
public class PetSO : ScriptableObject
{
    public string id;
    public string petName;
    public Sprite icon;
    [TextArea] public string description;

    public SkillSO skill; // 이 펫이 사용하는 고유 스킬
}
