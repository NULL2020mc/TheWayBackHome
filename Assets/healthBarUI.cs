using UnityEngine;
using UnityEngine.UI;
using TMPro; // �����ʹ�� TextMeshPro ����Ҫ��һ��

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public Slider healthSlider;
    public TextMeshProUGUI healthText; // ����õ��� TMP �ı����������ͨ Text�����Ըĳ� Text

    private void Start()
    {
        if (playerHealth == null)
        {
            // �����ڳ������Զ�Ѱ�Ҵ� PlayerHealth �Ķ���
            playerHealth = FindObjectOfType<PlayerHealth>();
        }

        if (playerHealth != null && healthSlider != null)
        {
            healthSlider.maxValue = playerHealth.maxHealth;
            healthSlider.value = playerHealth.currentHealth;
            UpdateHealthText();
        }
    }

    private void Update()
    {
        if (playerHealth == null || healthSlider == null) return;

        healthSlider.maxValue = playerHealth.maxHealth;
        healthSlider.value = playerHealth.currentHealth;
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        if (healthText == null) return;

        healthText.text = $"{Mathf.RoundToInt(playerHealth.currentHealth)} / {Mathf.RoundToInt(playerHealth.maxHealth)}";
    }
}
