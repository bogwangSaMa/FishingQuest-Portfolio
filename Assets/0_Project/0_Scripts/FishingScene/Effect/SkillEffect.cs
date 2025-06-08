using System;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SkillEffect : MonoBehaviour
{
    private Animator animator;
    private Transform targetFollow; // 따라갈 대상
    private Vector3 offset;
    private bool isFollowing;

    public Action<Vector3> OnHit;
    public Action OnComplete;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// 스킬 재생. followTarget이 있으면 따라간다.
    /// </summary>
    public void Play(AnimatorOverrideController overrideCtrl, Transform followTarget = null, Vector3? positionOffset = null)
    {
        animator.runtimeAnimatorController = overrideCtrl;
        animator.SetTrigger("Play");

        targetFollow = followTarget;
        offset = positionOffset ?? Vector3.zero;
        isFollowing = targetFollow != null;

        // 초기 위치 설정
        transform.position = isFollowing ? targetFollow.position + offset : transform.position;
    }

    void LateUpdate()
    {
        if (isFollowing && targetFollow != null)
        {
            transform.position = targetFollow.position + offset;
        }
    }

    // 애니메이션 이벤트
    void AnimationEvent_OnHit()
    {
        OnHit?.Invoke(transform.position);
    }

    void AnimationEvent_OnComplete()
    {
        OnComplete?.Invoke();
    }
}
