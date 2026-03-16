using UnityEngine;

public class SimpleBoss : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;

    [Header("Stats")]
    public float detectRange = 10f;
    public float maxHealth = 300f;
    public float currentHealth;
    public float moveSpeed = 2f;
    public float meleeRange = 2.5f;
    public float meleeDamage = 20f;
    public float meleeCooldown = 2f;

    private float meleeTimer;
    private bool isDead = false;
    public bool detected = false;

    private void Awake()
    {
        animator.SetBool("isMoving", false);
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    private void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if (isDead || player == null) return;

        meleeTimer -= Time.deltaTime;

        // �ƶ� & ����
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectRange) detected = true;

        if(distance > detectRange)
        {
            if (!detected)
            {
                animator.SetBool("isMoving", false);
                return;
            }
            
        }

        animator.SetBool("detected", true);

        if (distance > meleeRange)
        {
            // ������ƶ�
            Vector3 dir = (player.position - transform.position);
            dir.y = 0;
            dir.Normalize();

            transform.position += dir * moveSpeed * Time.deltaTime;

            // ������ң�ֻ��ˮƽ����ת��
            if (dir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
            }

            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);

            // �ڹ�����Χ�ڣ����Խ�ս����
            if (meleeTimer <= 0f)
            {
                animator.SetTrigger("MeleeAttack");
                meleeTimer = meleeCooldown;
                // ʵ���˺������ڶ����¼��е��� BossAttackHit() ������ҿ�Ѫ
            }
        }
    }

    /// <summary>
    /// ����ҽ�ս����������ʱ����
    /// </summary>
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
        else
        {
            animator.SetTrigger("Hit");
        }
    }

    private void Die()
    {
        isDead = true;
        animator.SetTrigger("Die");
        // ��ֹ�����߼�
        // �����ڶ������ͨ�� Animation Event ���� DestroyBoss() ��
        destroyBoss();
    }

    // ʾ�����ڽ�ս�����м��� Animation Event���������������������˺�
    public void BossMeleeHit()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= meleeRange + 0.5f)
        {
            // �ҵ���ҵ������ű������� PlayerHealth
            var health = player.GetComponent<PlayerHealth>();
            if (health != null)
                print("take damage");
            {
                health.TakeDamage(meleeDamage);
            }
        }
    }

    public void destroyBoss()
    {
        Destroy(gameObject,2f);
    }
}