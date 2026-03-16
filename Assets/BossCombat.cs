using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BossCombat : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;               // ģ���ϵ� Animator
    public Transform modelRoot;             // ģ�ͳ����ã���� Animator �������壩

    [Header("Ranges")]
    public float wakeRange = 15f;         // ��ҿ���������룬Boss ������
    public float attackRange = 3f;          // ����������룬Boss ���Թ���
    public float leashRange = 25f;         // �������������룬Boss �س�����

    [Header("Movement")]
    public float moveSpeed = 3.0f;
    public float returnSpeed = 3.5f;        // �س������Կ�һ��
    public float rotateSpeed = 10f;

    [Header("Attack Settings")]
    public float attack1Damage = 15f;
    public float attack1Cooldown = 1.5f;
    public float attack2Damage = 40f;
    public float attack2Cooldown = 8f;

    [Header("Stats")]
    public float maxHealth = 2400f;
    public float currentHealth;
    public bool isAttacking = false;

    [Header("knockBcak")]
    public float knockbackForce = 8f;     // �����ٶȣ�Խ����Խ�졢ԽԶ��
    public float knockbackDuration = 0.25f; // ����ʱ�䣨�룩

    [Header("Portal")]
    public GameObject portalPrefab;      // 传送阵预制体
    public Vector3 portalOffset = Vector3.zero; // 传送阵相对出生点的偏移（如果要高一点等）
    public Canvas ui;

    [Header("Sun")]
    public SunController sun;

    // �ڲ�״̬
    private Vector3 spawnPosition;
    private bool isDead = false;
    private bool isActive = false;        // �Ƿ����ս���߼�
    private bool isReturning = false;     // �Ƿ��ڻس�����

    private float attack1Timer = 0f;
    private float attack2Timer = 0f;

    private CharacterController controller;
    private Camera mainCam;

    private void Awake()
    {
        currentHealth = maxHealth;
        spawnPosition = transform.position;
        controller = GetComponent<CharacterController>();
        mainCam = Camera.main;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (modelRoot == null && animator != null)
            modelRoot = animator.transform;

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
        if (isDead) return;
        if (player == null) return;

        // ��ȴ��ʱ
        attack1Timer -= Time.deltaTime;
        attack2Timer -= Time.deltaTime;

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        float distToSpawn = Vector3.Distance(transform.position, spawnPosition);
        float playerToSpawn = Vector3.Distance(player.position, spawnPosition);

        // 1. ���̫Զ���س��߼�
        if (isActive && playerToSpawn > leashRange)
        {
            isActive = false;
            isReturning = true;
            currentHealth = maxHealth;
        }

        // 2. ���س�����
        if (isReturning)
        {
            if (playerToSpawn < leashRange)
            {
                isReturning = false;
                isActive = true;

            }
            else
            {
                ReturnToSpawn(distToSpawn);
                return;
            }
               
        }

        // 3. ��ҽ��뻽�ѷ�Χ������ AI
        if (!isActive && playerToSpawn <= leashRange)
        {
            isActive = true;
        }

        // 4. δ������� IdleNormal
        if (!isActive)
        {
            animator.SetBool("IsMoving", false);
            animator.SetBool("InBattle", false);
            return;
        }

        // 5. ����󣺿���ս���߼�
        animator.SetBool("InBattle", true);

        // ʼ�ճ������
        FaceTarget(player.position);

        if (distToPlayer > attackRange)
        {
            // ׷���������ܹ���
            MoveTowards(player.position, moveSpeed);
            animator.SetBool("IsMoving", true);
        }
        else
        {
            // �Ѿ�����������
            animator.SetBool("IsMoving", false);
            TryAttack();
        }
    }

    private void MoveTowards(Vector3 targetPos, float speed)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.01f) return;

        dir.Normalize();
        Vector3 velocity = dir * speed;
        controller.SimpleMove(velocity);
    }

    private void FaceTarget(Vector3 targetPos)
    {
        Vector3 dir = targetPos - modelRoot.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        modelRoot.rotation = Quaternion.Slerp(modelRoot.rotation, targetRot, rotateSpeed * Time.deltaTime);
    }

    private void ReturnToSpawn(float distToSpawn)
    {
        animator.SetBool("InBattle", false);

        if (distToSpawn > 0.2f)
        {
            animator.SetBool("IsMoving", true);
            FaceTarget(spawnPosition);
            MoveTowards(spawnPosition, returnSpeed);
        }
        else
        {
            // ��������㣬��������
            animator.SetBool("IsMoving", false);
            isReturning = false;
            ResetCombatState();
        }
    }

    private void ResetCombatState()
    {
        attack1Timer = 0f;
        attack2Timer = 0f;
    }

    private void TryAttack()
    {
        // ���ȿ��Ǵ��� Attack02
        if(sun != null)
        {
            if (sun.isDay)
            {
                if (attack2Timer <= 0f &&!isAttacking)
                {
                    animator.ResetTrigger("Attack01");
                    animator.SetTrigger("Attack02");
                    attack2Timer = attack2Cooldown;
                    return;
                }
            }
        }
        else
        {
            if (attack2Timer <= 0f &&!isAttacking)
                {
                    animator.ResetTrigger("Attack01");
                    animator.SetTrigger("Attack02");
                    attack2Timer = attack2Cooldown;
                    return;
                }
        }
        

        // ��Ȼ�����չ�
        if (attack1Timer <= 0f && !isAttacking)
        {
            animator.ResetTrigger("Attack02");
            animator.SetTrigger("Attack01");
            attack1Timer = attack1Cooldown;
        }
        // �������� CD����ʱ Boss ֻ��������վ�ţ���һ��ѹ�ȸ�
    }

    // === �������붯���¼���ϵ��˺����� ===
    // �� Attack01 �����Ļӻ��ؼ�֡���¼������� BossAttack1Hit
    public void BossAttack1Hit()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= attackRange + 0.5f)  // ��΢��������
        {
            var hp = player.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.TakeDamage(attack1Damage);
        }
    }

    // �� Attack02 ��ת�������������ɹؼ�֡���¼������� BossAttack2Hit
    public void BossAttack2Hit()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        // ��ת���з�Χ������΢��Щ
        if (dist <= attackRange + 2.0f)
        {
            var hp = player.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.TakeDamage(attack2Damage);
        }
    }

    // ����Ҵ�ʱ�ⲿ����
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        if (isReturning) return;
        currentHealth -= damage;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
        else
        {
            animator.SetTrigger("GetHit");
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.SetTrigger("Die");
        animator.SetBool("IsMoving", false);
        animator.SetBool("InBattle", false);

        // 死亡后生成传送阵
        SpawnPortal();
    }
    private void SpawnPortal()
    {
        if (portalPrefab == null)
        {
            Debug.LogWarning("BossInForest: portalPrefab 未赋值，无法生成传送阵。");
            return;
        }
        if(ui == null)
        {
            Debug.LogWarning("BossInForest: ui 未赋值，无法生成ui。");
            return;
        }

        // 出生点 + 微调偏移
        Vector3 portalPos = spawnPosition + portalOffset;
        Quaternion portalRot = Quaternion.identity; // 如果 FX 有方向需求可以改

        Instantiate(portalPrefab, portalPos, portalRot);
        Instantiate(ui, portalPos, portalRot);
    }

    public void attackStart()
    {
        isAttacking = true;
    }

    public void attackEnds()
    {
        isAttacking = false;
    }

    /// �� Attack02 �����ؼ�֡���ã������ʩ�ӻ���
    /// ���� BossAttack2Hit �ֿ�������һ֡����˺��ֶ�λ��ˣ�
    /// </summary>
    public void BossAttack2Knockback()
    {
        if (player == null) return;

        // ����� Boss ָ����ҵķ���Ȼ������ˣ���ұ��ƿ���
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;

        dir.Normalize();

        // �ҵ���ҽű������� Knockback
        var kb = player.GetComponent<PlayerKnockback>();  // �ű�������Ը�
        if (kb != null)
        {
            kb.Knockback(dir, knockbackForce, knockbackDuration);
          
        }
    }
}