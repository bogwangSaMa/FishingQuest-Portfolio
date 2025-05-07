using System.Collections;
using UnityEngine;

public class TestParticleButton : MonoBehaviour
{
    public GameObject particlePrefab;

    [Header("테스트 파라미터")]
    public Vector3 spawnPosition = Vector3.zero;
    public float testSpeed = 2f;
    public int testCount = 10;
    public float testRadius = 0.2f;


    public float damageSpeed = 1f;
    public float damageTime = 0.5f;
    public int damageCount = 5;

    public void TriggerTestParticle()
    {
        if (particlePrefab == null) return;

        GameObject obj = Instantiate(particlePrefab, spawnPosition, Quaternion.identity);

        ParticleController skill = obj.GetComponent<ParticleController>();
        if (skill != null)
        {
            skill.PlayEffect(spawnPosition, testSpeed, testCount, testRadius);
        }
    }


    public void TestShowDamage()
    {
        StartCoroutine(ShowDamageBurst());
    }

    private IEnumerator ShowDamageBurst()
    {
        // 기본 시작 위치를 (0, 0, 0)으로 설정
        Vector3 basePosition = Vector3.zero;
        for (int i = 0; i < damageCount; i++)
        {
            // 매 반복마다 Y 좌표에 i만큼의 오프셋을 추가
            Vector3 testPosition = basePosition + new Vector3(0, i, 0);
            DamageManager.Instance.ShowDamage(testPosition, 999999, false, damageSpeed, damageTime);
            Debug.Log(testPosition.ToString());
            yield return new WaitForSeconds(0.1f);
        }
    }


}
