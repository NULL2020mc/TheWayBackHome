using UnityEngine;
using System.Collections;

public class sand_castle : MonoBehaviour
{
    [Header("检测设置")]
    public float detectionRadius = 3f; // 检测玩家的半径
    public LayerMask playerLayer = 1; // 玩家所在的层
    
    [Header("消失效果")]
    public GameObject disappearParticlePrefab; // 粒子动画的预制体
    public float disappearDuration = 1f; // 每次消失的持续时间
    public Vector3 particleOffset = Vector3.zero; // 粒子效果的偏移位置
    
    public Renderer objectRenderer; // 物体的渲染器
    private Transform player; // 玩家引用
    private bool isPlayerNear = false; // 玩家是否在附近
    private int pressCount = 0; // E键按下次数
    private bool isDisappearing = false; // 是否正在消失过程中
    private Collider objectCollider; // 物体的碰撞箱
    private GameObject currentParticleInstance; // 当前粒子实例
    public bool hasRemoved = false;

    void Start()
    {
        // 获取玩家引用
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        // 如果没有指定渲染器，自动获取
        if (objectRenderer == null)
            objectRenderer = GetComponent<Renderer>();
        
        // 获取碰撞箱
        objectCollider = GetComponent<Collider>();
    }
    
    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        CheckPlayerDistance();
        
        if (isPlayerNear && !isDisappearing && pressCount < 4)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartDisappearing();
            }
        }
    }
    
    void CheckPlayerDistance()
    {
        if (player == null) return;
        
        float distance = Vector3.Distance(transform.position, player.position);
        bool wasPlayerNear = isPlayerNear;
        isPlayerNear = distance <= detectionRadius;
        
        // 玩家进入检测范围时显示UI提示
        if (isPlayerNear && !wasPlayerNear)
        {
            Debug.Log("按E键切割物体");
        }
    }
    
    void StartDisappearing()
    {
        pressCount++;
        isDisappearing = true;
        
        // 播放粒子效果
        PlayParticleEffect();
        
        // 开始消失协程
        StartCoroutine(DisappearCoroutine());
    }
    
    void PlayParticleEffect()
    {
        if (disappearParticlePrefab != null)
        {
            // 销毁之前可能存在的粒子实例
            if (currentParticleInstance != null)
            {
                Destroy(currentParticleInstance);
            }
            
            // 在指定位置实例化粒子效果
            Vector3 spawnPosition = transform.position + particleOffset;
            currentParticleInstance = Instantiate(disappearParticlePrefab, spawnPosition, Quaternion.identity);
            
            // 获取粒子系统组件并播放
            ParticleSystem particleSystem = currentParticleInstance.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                particleSystem.Play();
                Debug.Log("实例化并播放粒子效果，按下次数: " + pressCount);
            }
            else
            {
                Debug.LogWarning("粒子预制体上没有找到ParticleSystem组件！");
            }
        }
        else
        {
            Debug.LogWarning("粒子预制体未分配！");
        }
    }
    
    IEnumerator DisappearCoroutine()
    {
        // 等待消失持续时间
        yield return new WaitForSeconds(disappearDuration);
        
        // 如果是第四次按下，完全隐藏物体和碰撞箱
        if (pressCount >= 4)
        {
            SetObjectVisibility(false);
            hasRemoved = true;
            
            // 销毁粒子实例
            if (currentParticleInstance != null)
            {
                Destroy(currentParticleInstance);
                currentParticleInstance = null;
            }
            
            Debug.Log("物体已完全消失");
        }
        
        isDisappearing = false;
    }
    
    void SetObjectVisibility(bool isVisible)
    {
        if (objectRenderer != null)
            objectRenderer.enabled = isVisible;
            
        // 同时设置碰撞箱的可见性
        if (objectCollider != null)
            objectCollider.enabled = isVisible;
    }
    
    // 重置物体状态（可选功能）
    [ContextMenu("重置物体")]
    public void ResetObject()
    {
        pressCount = 0;
        isDisappearing = false;
        SetObjectVisibility(true);
        
        // 销毁粒子实例
        if (currentParticleInstance != null)
        {
            Destroy(currentParticleInstance);
            currentParticleInstance = null;
        }
        
        Debug.Log("物体已重置");
    }
    
    // 在Scene视图中显示检测范围
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        // 显示粒子生成位置
        if (disappearParticlePrefab != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position + particleOffset, Vector3.one * 0.5f);
        }
    }
}