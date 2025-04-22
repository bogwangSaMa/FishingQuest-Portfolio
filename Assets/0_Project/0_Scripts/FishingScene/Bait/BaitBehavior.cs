using System.Collections;
using UnityEngine;

public class BaitBehavior : MonoBehaviour
{
    [Header("Wave Effect Settings")]
    public GameObject wavePrefab;
    public Vector3 waveOffset = Vector3.zero;

    [Header("Bite Settings")]
    public float biteDelayMin = 2f;
    public float biteDelayMax = 4f;
    public int biteCount = 10;
    public float biteAnimationDuration = 0.1f;
    public float interBiteDelayMin = 0.1f;
    public float interBiteDelayMax = 1.5f;
    public float biteAmplitude = 0.2f;

    [Header("Retrieval Settings")]
    public Vector3 retrievalPosition;

    [SerializeField] private Transform fakeBait; // 인스펙터에 할당

    private bool isRetrievable = false;
    public bool IsRetrievable => isRetrievable;

    private bool isRetrieving = false;
    public bool IsRetrievingAnimation => isRetrieving;

    public System.Action OnBaitSuccess;
    public System.Action OnBaitRetrieved;

    public void OnLanding()
    {
        SpawnRipple();
        isRetrievable = true;
        StartCoroutine(BiteRoutine());
    }

    private IEnumerator BiteRoutine()
    {
        float initialDelay = Random.Range(biteDelayMin, biteDelayMax);
        yield return new WaitForSeconds(initialDelay);

        Vector3 originalPos = transform.position;
        float cumulativeBatingProbability = 0.05f;

        for (int i = 0; i < biteCount; i++)
        {
            float elapsed = 0f;
            bool rippleSpawned = false;

            while (elapsed < biteAnimationDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / biteAnimationDuration;
                float offset = -biteAmplitude * Mathf.Sin(Mathf.PI * t);
                transform.position = originalPos + new Vector3(0, offset, 0);

                if (!rippleSpawned && t >= 0.5f)
                {
                    SpawnRipple();
                    rippleSpawned = true;
                }
                yield return null;
            }

            transform.position = originalPos;

            if (Random.Range(0f, 1f) < cumulativeBatingProbability)
            {
                OnBaitSuccess?.Invoke();
                yield return StartCoroutine(SinkAnimation());
                yield break;
            }

            cumulativeBatingProbability += 0.20f;
            yield return new WaitForSeconds(Random.Range(interBiteDelayMin, interBiteDelayMax));
        }
    }

    private IEnumerator SinkAnimation()
    {
        Vector3 startPos = fakeBait.position;
        Vector3 targetPos = startPos + new Vector3(0, -1f, 0);
        float duration = 0.2f;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            fakeBait.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        fakeBait.position = targetPos;
    }

    public void RetrieveBait()
    {
        if (!isRetrievable || isRetrieving) return;

        isRetrieving = true;
        StopAllCoroutines();
        StartCoroutine(RetrievalAnimation());
    }

    private IEnumerator RetrievalAnimation()
    {
        float duration = 0.5f;
        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, retrievalPosition, elapsed / duration);
            yield return null;
        }

        transform.position = retrievalPosition;
        gameObject.SetActive(false);
        isRetrieving = false;
        OnBaitRetrieved?.Invoke();
    }

    private void SpawnRipple()
    {
        if (wavePrefab == null) return;

        Vector3 wavePos = transform.position + waveOffset;
        GameObject ripple = Instantiate(wavePrefab, wavePos, Quaternion.identity);
        Destroy(ripple, 0.5f);
    }
}
