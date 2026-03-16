using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class LockEventListener : MonoBehaviour
{
    [Header("监听设置")]
    [Tooltip("需要监听的层级")]
    public LayerMask targetLayers = -1; // 默认所有层
    
    [Tooltip("需要监听的锁定次数")]
    public int requiredLockCount = 4;
    
    [Header("消失效果设置")]
    [Tooltip("消失时是否播放动画")]
    public bool useAnimation = false;
    
    [Tooltip("消失动画的触发器名称")]
    public string disappearAnimationTrigger = "Disappear";
    
    [Tooltip("消失延迟时间（秒）")]
    public float disappearDelay = 0f;
    
    [Tooltip("消失后是否销毁物体")]
    public bool destroyOnDisappear = false;
    
    [Header("调试信息")]
    [Tooltip("当前已锁定的物品计数")]
    public int currentLockCount = 0;
    
    [Tooltip("已锁定的物品列表")]
    public List<GameObject> lockedItems = new List<GameObject>();
    
    private Animator animator;
    public bool hasDisappeared = false;
    private bool isSubscribed = false;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        
        SubscribeToLockEvents();
        
        Debug.Log($"LockEventListener 开始监听，需要 {requiredLockCount} 次锁定");
        Debug.Log($"目标层级: {LayerMaskToString(targetLayers)}");
    }
    
    void OnEnable()
    {
        SubscribeToLockEvents();
    }
    
    void OnDisable()
    {
        UnsubscribeFromLockEvents();
    }
    
    void OnDestroy()
    {
        UnsubscribeFromLockEvents();
    }
    
    private void SubscribeToLockEvents()
    {
        if (!isSubscribed)
        {
            TetrisPuzzle.OnItemLocked += OnItemLocked;
            isSubscribed = true;
            Debug.Log("已订阅 TetrisPuzzle 锁定事件");
        }
    }
    
    private void UnsubscribeFromLockEvents()
    {
        if (isSubscribed)
        {
            TetrisPuzzle.OnItemLocked -= OnItemLocked;
            isSubscribed = false;
            Debug.Log("已取消订阅锁定事件");
        }
    }
    
    private void OnItemLocked(TetrisPuzzle lockedItem, GameObject lockedObject)
    {
        // 如果已经消失，不再处理事件
        if (hasDisappeared) 
        {
            Debug.Log("已经消失，忽略锁定事件");
            return;
        }
        
        Debug.Log($"收到锁定事件 - 物体: {lockedObject.name}, 层级: {LayerMask.LayerToName(lockedObject.layer)}");
        
        if (IsLayerInLayerMask(lockedObject.layer, targetLayers))
        {
            // 检查物品是否已经在列表中（避免重复计数）
            if (!lockedItems.Contains(lockedObject))
            {
                lockedItems.Add(lockedObject);
                currentLockCount++;
                
                Debug.Log($"✅ 层级匹配! 监听到锁定事件: {lockedObject.name}，当前计数: {currentLockCount}/{requiredLockCount}");
                
                // 检查是否达到目标次数
                if (currentLockCount >= requiredLockCount)
                {
                    TriggerDisappear();
                }
            }
            else
            {
                Debug.LogWarning($"物品 {lockedObject.name} 已经被计数过，跳过重复计数");
            }
        }
        else
        {
            Debug.LogWarning($"❌ 层级不匹配: {lockedObject.name} 的层级 '{LayerMask.LayerToName(lockedObject.layer)}' 不在目标层级 {LayerMaskToString(targetLayers)} 中");
        }
    }
    
    private bool IsLayerInLayerMask(int layer, LayerMask layerMask)
    {
        return ((1 << layer) & layerMask) != 0;
    }
    
    private string LayerMaskToString(LayerMask layerMask)
    {
        List<string> layerNames = new List<string>();
        for (int i = 0; i < 32; i++)
        {
            if (((1 << i) & layerMask) != 0)
            {
                string layerName = LayerMask.LayerToName(i);
                if (!string.IsNullOrEmpty(layerName))
                {
                    layerNames.Add(layerName);
                }
            }
        }
        return string.Join(", ", layerNames);
    }
    
    private void TriggerDisappear()
    {
        if (hasDisappeared) return;
        
        hasDisappeared = true;
        
        Debug.Log($"🎉 达到目标锁定次数 {requiredLockCount}，触发消失效果");
        
        // 取消订阅事件，避免重复触发
        UnsubscribeFromLockEvents();
        
        // 如果有延迟，使用协程延迟执行
        if (disappearDelay > 0)
        {
            StartCoroutine(DisappearWithDelay());
        }
        else
        {
            ExecuteDisappear();
        }
    }
    
    private IEnumerator DisappearWithDelay()
    {
        Debug.Log($"⏰ 等待 {disappearDelay} 秒后消失");
        yield return new WaitForSeconds(disappearDelay);
        ExecuteDisappear();
    }
    
private void ExecuteDisappear()
{
    Debug.Log("🎬 播放动画但不销毁物体，禁用碰撞体和渲染器");
            // 禁用所有碰撞体
            Collider[] colliders = GetComponentsInChildren<Collider>();
            foreach (Collider collider in colliders)
            {
                collider.enabled = false;
            }
            
            // 禁用所有渲染器
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = false;
            }
}
    
    private float GetAnimationLength(string triggerName)
    {
        if (animator == null) return 0f;
        
        RuntimeAnimatorController ac = animator.runtimeAnimatorController;
        if (ac != null)
        {
            foreach (AnimationClip clip in ac.animationClips)
            {
                if (clip.name.Contains(triggerName) || clip.name.ToLower().Contains("disappear"))
                {
                    return clip.length;
                }
            }
        }
        return 0f;
    }
    
    public void ForceDisappear()
    {
        TriggerDisappear();
    }
    
    public void ResetCounter()
    {
        currentLockCount = 0;
        lockedItems.Clear();
        hasDisappeared = false;
        
        // 重新订阅事件
        SubscribeToLockEvents();
        
        Debug.Log("🔄 锁定计数器已重置");
    }
    
    public void SetRequiredLockCount(int newCount)
    {
        requiredLockCount = newCount;
        Debug.Log($"🎯 目标锁定次数已设置为: {requiredLockCount}");
    }
    
    public string GetLockStatus()
    {
        return $"{currentLockCount}/{requiredLockCount}";
    }
    
    public bool HasDisappeared()
    {
        return hasDisappeared;
    }
    
    public void AddDebugLockedItem(GameObject debugItem)
    {
        if (!lockedItems.Contains(debugItem))
        {
            lockedItems.Add(debugItem);
            currentLockCount++;
            Debug.Log($"🔧 添加调试物品: {debugItem.name}，当前计数: {currentLockCount}/{requiredLockCount}");
            
            if (currentLockCount >= requiredLockCount)
            {
                TriggerDisappear();
            }
        }
    }
    
#if UNITY_EDITOR
    
    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            string statusText = $"🔒 Locks: {currentLockCount}/{requiredLockCount}\n";
            statusText += $"🎯 Target Layers: {LayerMaskToString(targetLayers)}\n";
            statusText += $"❓ HasDisappeared: {hasDisappeared}";
            
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2, statusText);
            
            Gizmos.color = hasDisappeared ? Color.green : (currentLockCount >= requiredLockCount ? Color.yellow : Color.red);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.5f, 0.3f);
        }
    }
#endif
}