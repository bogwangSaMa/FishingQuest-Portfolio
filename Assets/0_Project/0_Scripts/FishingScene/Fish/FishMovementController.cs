using UnityEngine;

public class FishMovementController : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float escapeSpeed = 2f;
    public float leftLimit = -6f;
    public float rightLimit = 9f;

    private float escapeTimer = 0f;
    private float escapeThreshold = 3f;

    private bool isBeingPulled = false;

    private bool isActive = false;

    private void Update()
    {
        if (!isActive) return;

        float speed = isBeingPulled ? -moveSpeed : escapeSpeed;

        transform.position += new Vector3(speed * Time.deltaTime, 0f, 0f);
        float x = Mathf.Clamp(transform.position.x, leftLimit, rightLimit);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);

        if (!isBeingPulled && x >= rightLimit)
        {
            escapeTimer += Time.deltaTime;
            if (escapeTimer >= escapeThreshold)
            {
                Debug.Log("줄이 끊어졌습니다!");
                // 낚시 실패 처리
            }
        }
        else
        {
            escapeTimer = 0f;
        }
    }

    public void SetPulling(bool pulling)
    {
        isBeingPulled = pulling;
    }

    public void Activate()
    {
        isActive = true;
    }
}
