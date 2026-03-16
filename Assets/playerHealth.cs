using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public Animator animator;
    public PlayerController controller;

    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public DeathUIManager deathUIManager;   // Inspector ��ֵ

    public bool isDead = false;

    private void Awake()
    {
        maxHealth = GlobalDataManager.currentLevel * 25 + 75;
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if(maxHealth != GlobalDataManager.currentLevel * 25 + 75){
            maxHealth = GlobalDataManager.currentLevel * 25 + 75;
            currentHealth = maxHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        if (controller != null && controller.dodging)
            return;

        if (isDead) return;   // �Ѿ����˾Ͳ��ٵ�Ѫ

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;   // �����ټ�Ѫ�����԰�����ģ�

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
    }

    /// <summary>
    /// ��ʼ������������ & ���ÿ��ƣ����� UI��
    /// </summary>
    public void Die()
    {
        isDead = true;

        // ������������
        if (animator != null)
            animator.SetTrigger("die");

        // ������ҿ���
        if (controller != null)
            controller.enabled = false;

        Debug.Log("Player died. Waiting for death animation to finish...");
        // �������ﵯ��������
    }

    /// <summary>
    /// �������������һ֡�� Animation Event ����
    /// </summary>
    public void OnDeathAnimationEnd()
    {
        

        if (deathUIManager != null)
        {
            deathUIManager.ShowDeathUI();
        }
        else
        {
            Debug.LogWarning("DeathUIManager δ��ֵ���޷���ʾ�������档");
        }
    }
}