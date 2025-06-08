using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class SkillButton : MonoBehaviour, IPointerDownHandler
{
    public int slotIndex;

    [SerializeField] private Image buttonImage;
    [SerializeField] private TextMeshProUGUI cooldownText;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color cooldownColor = Color.gray;

    private SkillSO skill;
    private float cooldownTimer = 0f;
    private bool isCoolingDown = false;

    public void SetSkill(ActiveSkillSO skill)
    {
        this.skill = skill;
        isCoolingDown = false;
        cooldownTimer = 0f;

        if (skill != null && skill.icon != null)
        {
            buttonImage.enabled = true;
            buttonImage.sprite = skill.icon;
        }
        else
        {
            buttonImage.enabled = false;   // ¾ÆÀÌÄÜ ¿ÏÀüÈ÷ ¼û±è
            buttonImage.sprite = null;
        }
        UpdateUI();
    }


    private void Update()
    {
        if (!isCoolingDown) return;

        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            cooldownTimer = 0f;
            isCoolingDown = false;
            cooldownText.text = "";
            UpdateUI();
        }
        else
        {
            cooldownText.text = Mathf.CeilToInt(cooldownTimer).ToString();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isCoolingDown) return;

        bool success = SkillButtonManager.Instance.TryCastSkill(slotIndex);
        if (success)
        {
            cooldownTimer = skill.cooldown;
            isCoolingDown = true;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        buttonImage.color = isCoolingDown ? cooldownColor : normalColor;
        cooldownText.gameObject.SetActive(isCoolingDown);
    }

    public void ResetCooldown()
    {
        cooldownTimer = 0f;
        isCoolingDown = false;
        cooldownText.text = "";
        UpdateUI();
    }
}
