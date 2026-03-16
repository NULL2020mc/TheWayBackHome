using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed, runSpeed, rotateSpeed, jumpForce, walkAnimationSpeed, runAnimatonSpeed;

    public Animator animator;
    public new Rigidbody rigidbody;

    Vector3 offset;

    public float distToGround;

    public bool isGrounded;
    public bool dodging = false;
    public bool isAttacking = false;
    public bool isJumping = false;
    public float dodgeSpeed = 3f;

    [Header("Dodge")]
    public float dodgeCooldown = 2f;      // 翻滚 CD（秒）
    public float lastDodgeTime = -999f;  // 上次翻滚时间

    [Header("AttackWave")]
    public GameObject wavePrefab;
    public Transform waveSpawnPoint;
    public float waveSpeed = 10f;
    public Camera cam;
    public float waveDamage = 20f;

    [Header("Melee Attack")]
    public float meleeRange = 1f;          // 近战攻击半径
    public float meleeDamage = 20f;          // 近战伤害
    public LayerMask enemyLayer;             // 敌人所在的 Layer（目前近战没用到，可以后扩展）
    public Transform meleePoint;             // 攻击检测的中心点（一般放在角色胸口/武器前方）

    [Header("Targeting")]
    public LayerMask groundLayer;            // 在 Inspector 里勾选地面的 Layer，用来接收鼠标射线
    public float targetSearchRadius = 5f;    // 鼠标点击点附近搜索最近敌人的半径

    // Start is called before the first frame update
    void Start()
    {
        //RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        rigidbody = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        distToGround = GetComponent<Collider>().bounds.extents.y;

        waveDamage = GlobalDataManager.currentLevel * 3;
        meleeDamage = GlobalDataManager.currentLevel * 6;

        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        waveDamage = GlobalDataManager.currentLevel * 3;
        meleeDamage = GlobalDataManager.currentLevel * 6;
        // 翻滚（带 CD）
        if (Input.GetKeyDown(KeyCode.C) && isGrounded && !isJumping && Time.time >= lastDodgeTime + dodgeCooldown)
        {
            animator.SetTrigger("dodge");
            dodging = true;
            isAttacking = false;
            lastDodgeTime = Time.time;
        }

        if (isAttacking)
        {
            // 攻击时锁定移动动画参数
            animator.SetFloat("Vertical", 0, 0.1f, Time.deltaTime);
            animator.SetFloat("Horizontal", 0, 0.1f, Time.deltaTime);
            animator.SetBool("run", false);

            // 不允许跳跃、冲刺等
            return;
        }

        isGrounded = Grounded();

        Vector3 movement = Vector3.zero;
        //Allow the player to move left and right
        movement.x = Input.GetAxis("Horizontal");
        //Allow the player to move forward and back
        movement.z = Input.GetAxis("Vertical");

        float speed = walkSpeed;
        float animSpeed = walkAnimationSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            movement *= 2f;
            speed = runSpeed;
            animSpeed = runAnimatonSpeed;
            animator.SetBool("run", true);
        }
        else
        {
            animator.SetBool("run", false);
        }

        if (dodging)
        {
            movement *= 1.5f;
        }

        transform.position += speed * movement;

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isJumping)
        {
            rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger("jump");
            isJumping = true;
        }
        if (isGrounded && !isJumping && !dodging && !isAttacking)
        {
            if (Input.GetKey(KeyCode.E))
            {
                // 按住 E：一直保持 qi = true
                animator.SetBool("qi", true);
            }
            else
            {
                // 松开 E：qi = false
                animator.SetBool("qi", false);
            }
        }
        else
        {
            // 在空中 / 翻滚 / 攻击中 强制关闭 qi
            animator.SetBool("qi", false);
        }

        // 左键：远程攻击 + 索敌 + 转向
        if (Input.GetMouseButtonDown(0) && !isJumping && !dodging)
        {
            // 鼠标点击时，尝试在点击点附近索敌并转向
            Transform target = FaceNearestEnemyAroundMouseClick();

            // 如果附近没有敌人，则朝鼠标点击地面点转向
            if (target == null)
            {
                FaceMousePoint();
            }

            animator.SetTrigger("attack");
            isAttacking = true;
        }

        // 右键：近战攻击（不做索敌，只靠范围碰撞）
        if (Input.GetMouseButtonDown(1) && !isJumping && !dodging)
        {
            animator.SetTrigger("meleeAttack");
            isAttacking = true;
            Transform target = FaceNearestEnemyAroundMouseClick();

            // 如果附近没有敌人，则朝鼠标点击地面点转向
            if (target == null)
            {
                FaceMousePoint();
            }
        }

        animator.SetFloat("Vertical", movement.z, 0.1f, Time.deltaTime);
        animator.SetFloat("Horizontal", movement.x, 0.1f, Time.deltaTime);
        animator.SetFloat("WalkSpeed", animSpeed);

        // 普通移动时朝移动方向
        if (movement != Vector3.zero && !isAttacking)
        {
            transform.rotation = Quaternion.LookRotation(movement);
        }
    }

    bool Grounded()
    {
        return Physics.Raycast(transform.position, -Vector3.up, distToGround, 9);
    }

    public void attackAnimationEnds()
    {
        isAttacking = false;
    }

    public void jumpEnds()
    {
        isJumping = false;
    }

    // 在远程攻击动画中出手那一帧调用
    public void shootTime()
    {
        // 出手前再尝试对准一次（可选）
        Transform target = FaceNearestEnemyAroundMouseClick();
        if (target == null)
        {
            FaceMousePoint();
        }

        ShootWave();
    }

    public void dodgeEnds()
    {
        dodging = false;
        transform.position = rigidbody.position;
    }

    public void ShootWave()
    {
        if (wavePrefab == null)
        {
            Debug.LogWarning("wavePrefab 没有赋值");
            return;
        }

        // 确定出生位置和朝向
        Vector3 spawnPos = waveSpawnPoint != null
            ? waveSpawnPoint.position
            : transform.position + transform.forward * 1f + Vector3.up * 1f;

        Quaternion spawnRot = transform.rotation * Quaternion.Euler(0, -180, 0);

        GameObject wave = Instantiate(wavePrefab, spawnPos, spawnRot);
        // 获取 WaveProjectile 组件并设置伤害值
        WaveProjectile waveProjectile = wave.GetComponent<WaveProjectile>();
        if (waveProjectile != null)
        {
            waveProjectile.SetDamage(waveDamage);
        }

        // 给气波初速度（有 Rigidbody 的情况下）
        Rigidbody waveRb = wave.GetComponent<Rigidbody>();
        if (waveRb != null)
        {
            waveRb.velocity = transform.forward * waveSpeed;
        }
    }

    // 在近战攻击动画的命中帧调用（动画事件）
    public void DoMeleeAttack()
    {
        // 以 meleePoint 为中心的球体范围检测，如果没指定，就用玩家自己位置
        Vector3 center = meleePoint != null
            ? meleePoint.position
            : transform.position + transform.forward * 0.8f;

        // 使用 OverlapSphere 获取附近所有 Collider
        Collider[] hits = Physics.OverlapSphere(center, meleeRange);

        foreach (Collider hit in hits)
        {
            // 通过 Tag 判断是不是敌人
            if (hit.CompareTag("enermy"))
            {
                SimpleBoss enermy = hit.GetComponent<SimpleBoss>();
                if (enermy != null)
                {
                    enermy.TakeDamage(meleeDamage);
                }

                BossCombat boss = hit.GetComponent<BossCombat>();
                if (boss != null)
                {
                    boss.TakeDamage(meleeDamage);
                }

                BossInForest ForestBoss = hit.GetComponent<BossInForest>();
                if (ForestBoss != null)
                {
                    ForestBoss.TakeDamage(meleeDamage);
                }

                BossOfHell FinalBoss = hit.GetComponent<BossOfHell>();
                if (FinalBoss != null)
                {
                    FinalBoss.TakeDamage(meleeDamage);
                }
            }
        }

        // （可选）调试：在 Console 看看打到了几个敌人
        Debug.Log("Melee hit " + hits.Length + " colliders.");
    }

    /// <summary>
    /// 在鼠标点击的地面位置附近寻找最近的 enermy，并让角色朝向它。
    /// 返回找到的敌人 Transform，没有则返回 null。
    /// </summary>
    public Transform FaceNearestEnemyAroundMouseClick()
    {
        if (cam == null) return null;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // 1. 用 Raycast 射到地面（或其他你定义的点击层）
        if (!Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            return null;
        }

        Vector3 clickPoint = hit.point;

        // 2. 在点击点周围搜索敌人
        Collider[] hits = Physics.OverlapSphere(clickPoint, targetSearchRadius);
        Transform nearestEnemy = null;
        float nearestSqrDist = float.MaxValue;

        foreach (Collider col in hits)
        {
            if (!col.CompareTag("enermy")) continue;

            Vector3 enemyPos = col.transform.position;
            float sqrDist = (enemyPos - clickPoint).sqrMagnitude;

            if (sqrDist < nearestSqrDist)
            {
                nearestSqrDist = sqrDist;
                nearestEnemy = col.transform;
            }
        }

        // 3. 找到最近敌人则朝它转向
        if (nearestEnemy != null)
        {
            Vector3 lookPos = nearestEnemy.position;
            lookPos.y = transform.position.y;

            Vector3 dir = lookPos - transform.position;
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(dir);
            }
        }

        return nearestEnemy;
    }

    /// <summary>
    /// 当附近没有敌人时，朝鼠标点击的地面点旋转。
    /// </summary>
    public void FaceMousePoint()
    {
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            Vector3 targetPos = hit.point;
            targetPos.y = transform.position.y; // 只绕 Y 轴

            Vector3 dir = targetPos - transform.position;
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }
    
}