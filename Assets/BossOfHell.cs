using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BossOfHell : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;               // ģ���ϵ� Animator
    public Transform modelRoot;             // ģ�ͳ����ã���� Animator �������壩

    [Header("Ranges")]
    public float wakeRange = 15f;           // ��ҿ���������룬Boss ������
    public float attackRange = 3f;          // �չ���Attack01����������
    public float leashRange = 25f;          // �������������룬Boss �س�����

    [Header("Attack02 Trigger Settings")]
    public float attack2TriggerRange = 10f;     // ͻ�̿ɴ�����������
    public float attack2TriggerMinRange = 3.5f; // ͻ�̴�������С���루��̫�������չ���
    public float attack2TriggerAngle = 70f;     // Boss ǰ�����ٶ��ڿɴ���ͻ��

    [Header("Movement")]
    public float moveSpeed = 3.0f;
    public float returnSpeed = 3.5f;        // �س������Կ�һ��
    public float rotateSpeed = 10f;

    [Header("Attack Settings")]
    public float attack1Damage = 15f;
    public float attack1Cooldown = 1.5f;
    public float attack2Damage = 40f;
    public float attack2Cooldown = 8f;

    [Header("Attack02 Dive Settings")]
    public float diveSpeed = 12f;              // �����ƶ��ٶ�
    public float diveStopDistance = 0.5f;      // ���븩��Ŀ���С�����������㵽��
    public float stopOffsetFromPlayer = 0.8f;  // �嵽���ǰ��һ�㣨����ұ��ֶ�Զ��
    public float maxDiveTime = 1.0f;           // ��ֹ��ס�����ͻ��ʱ��

    [Header("Stats")]
    public float maxHealth = 300f;
    public float currentHealth;
    public bool isAttacking = false;        // �Ƿ��ڽ������⹥����Attack01/Attack02��
 

    [Header("KnockBack")]
    public float knockbackForce = 8f;       // �����ٶȣ�Խ����Խ�졢ԽԶ��
    public float knockbackDuration = 0.25f; // ����ʱ�䣨�룩
    [Header("Portal")]
    public GameObject portalPrefab;      // 传送阵预制体
    public Vector3 portalOffset = Vector3.zero; // 传送阵相对出生点的偏移（如果要高一点等）
    public Canvas ui;

    // �ڲ�״̬
    private Vector3 spawnPosition;
    private bool isDead = false;
    private bool isActive = false;          // �Ƿ����ս���߼�
    private bool isReturning = false;       // �Ƿ��ڻس�����

    private float attack1Timer = 0f;
    private float attack2Timer = 0f;

    private CharacterController controller;
    private Camera mainCam;

    // Attack02 ��չ״̬
    private bool isChargingAttack2 = false; // Attack02 �����׶�
    private bool isDivingAttack2 = false;   // Attack02 ����׶�
    private Vector3 attack2DiveTarget;      // ��ǰ֡�����Ŀ��㣨��̬��
    private float attack2DiveTimer = 0f;    // ��¼ͻ���Ѿ��������

    // Attack02 �������������� Attack02 �ڼ��ֹ���������߼�����
    private bool isInAttack02 = false;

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

        // Attack02 - ����׶Σ����ȴ�������ִ�������߼�
        if (isDivingAttack2)
        {
            HandleAttack02Dive();
            // ��ȴ��ʱ��Ȼ�ƽ�
            attack1Timer -= Time.deltaTime;
            attack2Timer -= Time.deltaTime;
            return;
        }

        // Attack02 - �����׶Σ�ֻ������ң����ƶ������չ�
        if (isChargingAttack2)
        {
            FaceTarget(player.position);
            attack1Timer -= Time.deltaTime;
            attack2Timer -= Time.deltaTime;
            return;
        }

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

        // Attack02 ��������������� Attack02 ���������ڣ����ٿ�����������
        if (!isAttacking && !isInAttack02)
        {
            // ����ͻ�̻����չ�
            TryAttack(distToPlayer);
        }

        // ���û�ڹ��������Ҳ����չ������ڣ���׷�����
        if (!isAttacking && !isInAttack02)
        {
            // ֻҪ��û�����չ���Χ�����߹�ȥ
            if (distToPlayer > attackRange)
            {
                MoveTowards(player.position, moveSpeed);
                animator.SetBool("IsMoving", true);
            }
            else
            {
                animator.SetBool("IsMoving", false);
            }
        }
        else
        {
            animator.SetBool("IsMoving", false);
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
        if (modelRoot == null) return;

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
        isChargingAttack2 = false;
        isDivingAttack2 = false;
        isAttacking = false;
        isInAttack02 = false;
    }

    /// <summary>
    /// ��������ҵľ��� + �Ƕ��������� Attack02 ���� Attack01
    /// </summary>
    private void TryAttack(float distToPlayer)
    {
        // Attack02 �����ڼ������������
        if (isInAttack02 || isChargingAttack2 || isDivingAttack2) return;

        // ------------ ���ж��ܲ��ܷ�ͻ�� Attack02 ------------
        bool canUseAttack2ByCD = (attack2Timer <= 0f);

        // ������������ [attack2TriggerMinRange, attack2TriggerRange] ֮��
        bool inAttack2Distance =
            distToPlayer >= attack2TriggerMinRange &&
            distToPlayer <= attack2TriggerRange;

        // �Ƕ������������ Boss ǰ�� attack2TriggerAngle �Ƕ���
        Vector3 toPlayer = (player.position - transform.position);
        toPlayer.y = 0f;
        float angle = 0f;
        if (toPlayer.sqrMagnitude > 0.001f)
        {
            toPlayer.Normalize();
            Vector3 forward = modelRoot != null ? modelRoot.forward : transform.forward;
            forward.y = 0f;
            forward.Normalize();
            angle = Vector3.Angle(forward, toPlayer);
        }
        bool inAttack2Angle = angle <= attack2TriggerAngle;

        // ����ͻ�̣�CD�� + �ں��ʾ��� + ��ǰ������������
        if (canUseAttack2ByCD && inAttack2Distance && inAttack2Angle && !isAttacking)
        {
            StartAttack02Charge();
            return;
        }

        // ------------ �ٿ����չ� Attack01 ------------
        // �չ��������� attackRange �ڼ���
        if (attack1Timer <= 0f && distToPlayer <= attackRange + 0.2f && !isAttacking && !isInAttack02)
        {
            animator.ResetTrigger("Attack02");
            animator.SetTrigger("Attack01");
            attack1Timer = attack1Cooldown;
        }
        // ���������о�վ�ţ�Update �ᴦ���ƶ���
    }

    // ========== Attack02������ + ���� ==========

    /// <summary>
    /// ��ʼ Attack02 �������� AI ���ã�TryAttack�У�
    /// </summary>
    private void StartAttack02Charge()
    {
        isInAttack02 = true;          // Attack02 ����������ʼ

        isChargingAttack2 = true;
        isAttacking = true;
        attack2DiveTimer = 0f;        // ����ͻ�̼�ʱ

        animator.ResetTrigger("Attack01");
        animator.SetTrigger("Attack02");     // ���Ŵ�����ǰҡ�� Attack02 ����
        animator.SetBool("inAttack2", true);
        attack2Timer = attack2Cooldown;      // ���� CD
    }

    /// <summary>
    /// �� Attack02 ������������������һ֡�� AnimationEvent ���ã�
    /// ����ֻ�����л�������״̬�����������������յ㡣
    /// </summary>
    public void StartAttack02Dive()
    {
        if (player == null) return;

        isChargingAttack2 = false;
        isDivingAttack2 = true;
        isAttacking = true;          // ȷ���ڼ䲻�ᱻ��Ĺ�����ռ
        attack2DiveTimer = 0f;       // ����һ�̿�ʼ��ʱͻ��
        isInAttack02 = true;


        // �ȳ�����ҵ�ǰλ��
        FaceTarget(player.position);

        // ��ʼ��һ�ε�ǰĿ���Ϊ����ҵ�ǰλ�� - ƫ�ơ�
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude < 0.01f)
        {
            toPlayer = transform.forward;
        }
        toPlayer.Normalize();

        attack2DiveTarget = player.position - toPlayer * stopOffsetFromPlayer;
        attack2DiveTarget.y = transform.position.y;
    }

    /// <summary>
    /// ÿ֡���� Attack02 �����ƶ��߼����� Update �������ã�
    /// ����һ�������ڼ�ʵʱ׷����ҵ�ǰλ�á�
    /// </summary>
    private void HandleAttack02Dive()
    {
  
        isInAttack02 = true;
        if (player == null)
        {
            EndAttack02Dive();
            return;
        }

        // ��ʱ����ֹ��Ϊ��ײ֮���ԭ��һֱ�岻��
        attack2DiveTimer += Time.deltaTime;
        if (attack2DiveTimer >= maxDiveTime)
        {
            EndAttack02Dive();   // ʱ�䵽��ǿ�ƽ���
            return;
        }

        // ========== ʵʱ���㱾֡Ŀ��� ==========

        // ��ҵ�ǰ��λ�ã�ͳһ�� Boss �ĸ߶ȣ�
        Vector3 playerPos = player.position;
        playerPos.y = transform.position.y;

        // �� Boss ָ����ҵķ���
        Vector3 toPlayer = playerPos - transform.position;
        toPlayer.y = 0f;

        toPlayer.Normalize();

        // ��֡�ġ�Ŀ��㡱 = ��ҵ�ǰ���� - ���� * stopOffsetFromPlayer
        attack2DiveTarget = playerPos - toPlayer * stopOffsetFromPlayer;
        attack2DiveTarget.y = transform.position.y;

        // ʼ�ճ���֡��Ŀ���
        FaceTarget(attack2DiveTarget);

        // ���㵱ǰ��Ŀ���ľ���
        Vector3 dirToTarget = attack2DiveTarget - transform.position;
        dirToTarget.y = 0f;
        float sqrDist = dirToTarget.sqrMagnitude;

        // ����Ѿ��ǳ��ӽ�Ŀ��㣬����Ϊ�������
        float stopDist = diveStopDistance;
        if (sqrDist <= stopDist * stopDist)
        {
            // ��һ����΢�������� Boss ������Ŀ��
            Vector3 correctedPos = Vector3.Lerp(
                transform.position,
                attack2DiveTarget,
                0.7f            // 0~1��Խ������Խ��
            );
            correctedPos.y = transform.position.y;
            transform.position = correctedPos;

            //EndAttack02Dive();
       
            return;
        }

        // ��һ����Ŀ���ķ���
        dirToTarget.Normalize();

        // �� CharacterController ��Ŀ�귽���ƶ�
        Vector3 velocity = dirToTarget * diveSpeed;
        controller.SimpleMove(velocity);
    }

    /// <summary>
    /// �� Attack02 �������������һ֡���� AnimationEvent ���ã�
    /// �������߼����жϵ���Ŀ���ʱ����
    /// </summary>
    public void EndAttack02Dive()
    {
        // ����Ѿ����Ǹ���Ҳ���������Ҳ��ڹ����У������ظ�����
        if (!isDivingAttack2 && !isChargingAttack2 && !isAttacking && !isInAttack02)
            return;

        isDivingAttack2 = false;
        isChargingAttack2 = false;
        isAttacking = false;
        isInAttack02 = false;

        animator.SetBool("inAttack2", false);
        animator.SetBool("IsMoving", false);
    }

    // === �������붯���¼���ϵ��˺����� ===
    // �� Attack01 �����Ļӻ��ؼ�֡���¼������� BossAttack1Hit
    public void BossAttack1Hit()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= attackRange + 0.5f)  // ��΢��������
        {
            // ��ѡ���ټ�һ�����Ƿ���ǰ������У��
            if (!IsPlayerInFront(120f)) return;

            var hp = player.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.TakeDamage(attack1Damage);
        }
    }

    // �� Attack02 ���幥�����������ɹؼ�֡���¼������� BossAttack2Hit
    public void BossAttack2Hit()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // ֻ����һ����Χ�ڣ�����ǰ������������
        float hitRange = attackRange + 2.0f; // ͻ�̷�Χ��΢��һЩ
        if (dist <= hitRange && IsPlayerInFront(100f))
        {
            var hp = player.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.TakeDamage(attack2Damage);
        }
    }

    /// <summary>
    /// �� Attack02 �����ؼ�֡���ã������ʩ�ӻ��ˣ����ɣ�
    /// </summary>
    public void BossAttack2Knockback()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        float hitRange = attackRange + 2.0f;

        if (dist > hitRange) return;
        if (!IsPlayerInFront(100f)) return;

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

    /// <summary>
    /// ���ߺ������ж�����Ƿ��� Boss ǰ��ĳ���Ƕ���
    /// </summary>
    private bool IsPlayerInFront(float maxAngle)
    {
        if (player == null) return false;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude < 0.001f) return false;

        toPlayer.Normalize();
        Vector3 forward = modelRoot != null ? modelRoot.forward : transform.forward;
        forward.y = 0f;
        forward.Normalize();

        float angle = Vector3.Angle(forward, toPlayer);
        return angle <= maxAngle;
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
        SpawnPortal();
        // ������������������� AnimationEvent ���� Destroy(gameObject);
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

    // �����������Ķ������Ѿ����ã����Ա������� Attack01 �þ���
    public void attackStart()
    {
        if (isInAttack02) return;
        isAttacking = true;
    }

    public void attackEnds()
    {
        if (isInAttack02) return;
        isAttacking = false;
    }
}

