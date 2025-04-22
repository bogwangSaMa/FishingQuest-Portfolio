using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SkillEffect : MonoBehaviour
{
    Animator animator;
    public event Action<Vector3> OnHit;
    public event Action OnComplete;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// 스킬이 재생될 때 호출
    /// </summary>
    public void Play(AnimatorOverrideController overrideCtrl)
    {
        // 1) 오버라이드 컨트롤러 교체
        animator.runtimeAnimatorController = overrideCtrl;
        // 2) Play 트리거 발동
        animator.SetTrigger("Play");
    }

    // ▶ AnimationEvent로 호출
    void AnimationEvent_OnHit()
    {
        var pos = FishingCycleManager.Instance.baitManager.GetCurrentBaitPosition();
        OnHit?.Invoke(pos);
    }
    // ▶ AnimationEvent로 호출
    void AnimationEvent_OnComplete()
    {
        OnComplete?.Invoke();
    }
}
