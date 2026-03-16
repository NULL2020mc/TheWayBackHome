using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyHealthAndAttack : MonoBehaviour
{
    [Header("血量设置")]
    public float maxHealth = 50f;
    
    [Header("攻击设置")]
    public float attackDamage = 10f;
    public float attackInterval = 1f; 
    
    [Header("视觉反馈")]
    public Color damageColor = Color.red;
    public float flashDuration = 0.2f;
    
    [Header("血条设置")]
    public Transform healthBarPosition; 
    public Vector3 healthBarOffset = new Vector3(0, 0.5f, 0); 
    public float healthBarScale = 0.01f; 
    
    private float currentHealth;
    private bool isAttacking = false;
    private Coroutine attackCoroutine;
    private PlayerHealth playerHealth; 
    private Renderer enemyRenderer;
    private Color originalColor;
    
    private GameObject healthBarCanvas;
    private Image healthBarFill;
    private Image healthBarBackground;
    
    public event Action<float> OnEnemyDamaged;
    public event Action OnEnemyDeath;
    
    void Start()
    {
        currentHealth = maxHealth;
        
        // 获取渲染器组件用于受伤闪烁效果
        enemyRenderer = GetComponent<Renderer>();
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }
        
        // 初始化头顶血条
        InitializeHealthBar();
    }
    
    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        // 更新血条位置和朝向
        if (healthBarCanvas != null && healthBarCanvas.activeInHierarchy)
        {
            UpdateHealthBarPosition();
        }
    }
    
    // 初始化头顶血条
    private void InitializeHealthBar()
    {
        CreateHealthBar();
    }
    
    // 创建血条
    private void CreateHealthBar()
    {
        // 创建画布
        healthBarCanvas = new GameObject("HealthBarCanvas");
        
        // 设置血条位置
        if (healthBarPosition != null)
        {
            // 如果有指定位置，使用指定位置
            healthBarCanvas.transform.SetParent(healthBarPosition);
            healthBarCanvas.transform.localPosition = Vector3.zero + healthBarOffset;
        }
        else
        {
            // 否则使用默认头顶位置
            healthBarCanvas.transform.SetParent(transform);
            healthBarCanvas.transform.localPosition = new Vector3(0, 1.5f, 0) + healthBarOffset;
        }
        
        // 添加画布组件
        Canvas canvas = healthBarCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 1000;
        
        // 设置画布尺寸
        RectTransform canvasRect = healthBarCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(2f, 0.3f);
        
        // 设置画布缩放
        healthBarCanvas.transform.localScale = Vector3.one * healthBarScale;
        
        // 创建背景
        GameObject backgroundObj = new GameObject("HealthBarBackground");
        backgroundObj.transform.SetParent(healthBarCanvas.transform);
        backgroundObj.transform.localPosition = Vector3.zero;
        RectTransform bgRect = backgroundObj.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0);
        bgRect.anchorMax = new Vector2(1, 1);
        bgRect.sizeDelta = Vector2.zero;
        bgRect.anchoredPosition = Vector2.zero;
        
        healthBarBackground = backgroundObj.AddComponent<Image>();
        healthBarBackground.color = new Color(0.3f, 0.3f, 0.3f, 0.7f); // 半透明灰色背景
        
        // 创建填充
        GameObject fillObj = new GameObject("HealthBarFill");
        fillObj.transform.SetParent(healthBarCanvas.transform);
        fillObj.transform.localPosition = Vector3.zero;
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        
        // 设置填充的锚点
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.sizeDelta = Vector2.zero;
        fillRect.anchoredPosition = Vector2.zero;
        
        healthBarFill = fillObj.AddComponent<Image>();
        healthBarFill.color = Color.red;
        healthBarFill.type = Image.Type.Filled;
        healthBarFill.fillMethod = Image.FillMethod.Horizontal;
        healthBarFill.fillAmount = 1f; // 初始满血
        
        // 确保填充在背景前面
        healthBarFill.transform.SetAsLastSibling();
        
        // 确保血条初始状态正确
        UpdateHealthBar();
    }
    
    // 更新血条位置，使其始终面向摄像机
    private void UpdateHealthBarPosition()
    {
        // 始终面向摄像机
        if (Camera.main != null)
        {
            healthBarCanvas.transform.rotation = Camera.main.transform.rotation;
        }
    }
    
    // 小怪受到伤害
    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return; // 已死亡不再承受伤害
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0); // 确保血量不为负
        
        // 立即更新血条显示
        UpdateHealthBar();
        
        // 触发受伤事件
        OnEnemyDamaged?.Invoke(damage);
        
        // 受伤视觉反馈
        if (enemyRenderer != null)
        {
            StartCoroutine(DamageFlash());
        }
        
        // 检查死亡
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    // 更新血条显示
    private void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            // 计算血量百分比并设置填充量
            float healthPercent = currentHealth / maxHealth;
            healthBarFill.fillAmount = healthPercent;
            
            // 根据血量比例改变血条颜色
            if (healthPercent > 0.6f)
                healthBarFill.color = Color.green;
            else if (healthPercent > 0.3f)
                healthBarFill.color = Color.yellow;
            else
                healthBarFill.color = Color.red;
                
            // 调试信息
            Debug.Log($"血量更新: {currentHealth}/{maxHealth} ({healthPercent * 100}%), 填充量: {healthBarFill.fillAmount}");
        }
        else
        {
            Debug.LogError("血条填充图像未找到!");
        }
    }
    
    // 死亡处理
    private void Die()
    {
        Debug.Log(gameObject.name + " 已死亡。");
        
        // 停止攻击协程
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
        }
        
        // 隐藏血条
        if (healthBarCanvas != null)
        {
            healthBarCanvas.SetActive(false);
        }
        
        // 触发死亡事件
        OnEnemyDeath?.Invoke();
        
        gameObject.SetActive(false);
    }
    
    // 受伤闪烁效果
    private IEnumerator DamageFlash()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = damageColor;
            yield return new WaitForSeconds(flashDuration);
            enemyRenderer.material.color = originalColor;
        }
    }
    
    // 碰撞检测 - 开始攻击
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth healthComponent = other.GetComponent<PlayerHealth>();
            if (healthComponent != null)
            {
                playerHealth = healthComponent;
                isAttacking = true;
                attackCoroutine = StartCoroutine(AttackRoutine());
                Debug.Log("开始攻击玩家");
            }
        }
    }
    
    // 碰撞检测 - 持续攻击
    private void OnTriggerStay(Collider other)
    {
        // 如果还没有开始攻击但玩家在范围内，也启动攻击
        if (!isAttacking && other.CompareTag("Player"))
        {
            PlayerHealth healthComponent = other.GetComponent<PlayerHealth>();
            if (healthComponent != null && playerHealth == null)
            {
                playerHealth = healthComponent;
                isAttacking = true;
                attackCoroutine = StartCoroutine(AttackRoutine());
                Debug.Log("开始攻击玩家");
            }
        }
    }
    
    // 碰撞检测 - 停止攻击
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StopAttack();
            Debug.Log("停止攻击玩家");
        }
    }
    
    // 攻击协程 - 每秒攻击一次
    private IEnumerator AttackRoutine()
    {
        while (isAttacking && playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
            Debug.Log("小怪对玩家造成 " + attackDamage + " 点伤害");
            
            yield return new WaitForSeconds(attackInterval);
        }
        
        attackCoroutine = null;
    }
    
    // 停止攻击
    private void StopAttack()
    {
        isAttacking = false;
        playerHealth = null;
        
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }
    
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }
    
    // 在编辑器中可视化显示血条位置
    void OnDrawGizmosSelected()
    {
        // 获取碰撞器并绘制其范围
        Collider collider = GetComponent<Collider>();
        if (collider != null && collider.isTrigger)
        {
            Gizmos.color = Color.red;
            if (collider is BoxCollider)
            {
                BoxCollider box = collider as BoxCollider;
                Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
                Gizmos.DrawWireCube(box.center, box.size);
            }
            else if (collider is SphereCollider)
            {
                SphereCollider sphere = collider as SphereCollider;
                Gizmos.DrawWireSphere(transform.position + sphere.center, sphere.radius);
            }
            else if (collider is CapsuleCollider)
            {
                CapsuleCollider capsule = collider as CapsuleCollider;
                // 简化绘制胶囊碰撞体
                Gizmos.DrawWireSphere(transform.position + capsule.center, capsule.radius);
            }
        }
        
        // 绘制血条位置
        Vector3 barPosition;
        if (healthBarPosition != null)
        {
            barPosition = healthBarPosition.position + healthBarOffset;
        }
        else
        {
            barPosition = transform.position + new Vector3(0, 1.5f, 0) + healthBarOffset;
        }
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(barPosition, 0.1f);
        Gizmos.DrawLine(barPosition - Vector3.right * 0.2f, barPosition + Vector3.right * 0.2f);
        Gizmos.DrawLine(barPosition - Vector3.up * 0.2f, barPosition + Vector3.up * 0.2f);
    }
}