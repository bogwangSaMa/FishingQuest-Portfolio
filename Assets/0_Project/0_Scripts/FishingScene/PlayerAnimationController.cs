using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    public Animator animator;
    public string castTriggerName = "Cast";
    public string hooksetTriggerName = "Hookset";
    public string fightTriggerName = "Fight";
    public string rewardTriggerName = "Reward";

    public void PlayCastAnimation()
    {
        if (animator != null)
            animator.SetTrigger(castTriggerName);
    }

    public void PlayHooksetAnimation()
    {
        if (animator != null)
            animator.SetTrigger(hooksetTriggerName);
    }

    public void PlayFightAnimation()
    {
        if (animator != null)
            animator.SetTrigger(fightTriggerName);
    }

    public void PlayRewardAnimation()
    {
        if (animator != null)
            animator.SetTrigger(rewardTriggerName);
    }
}
