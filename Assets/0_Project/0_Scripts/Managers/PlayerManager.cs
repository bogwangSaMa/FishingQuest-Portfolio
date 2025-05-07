using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    /// <summary>
    /// 장비 장착 효과 등을 반영한 최종 공격력 계산
    /// </summary>
    public float GetFinalAttack()
    {
        // JSON 입출력은 PlayerDataManager에서 이미 처리되었으니,
        // 매번 최신 데이터를 PlayerDataManager에서 가져다 사용
        var data = PlayerDataManager.Instance.playerData;

        float baseAttack = data.baseStats.attack;

        // 장착한 릴(Rod) 스탯 추가
        RodSO rod = EquipmentManager.Instance.GetRod(data.equipped.rodId);
        if (rod != null) baseAttack += rod.attack;

        // ±3% 변동
        float offset = Random.Range(-0.03f, 0.03f);
        baseAttack *= 1f + offset;

        return baseAttack;
    }
}
