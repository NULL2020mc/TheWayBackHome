using UnityEngine;
using System.Collections;

public class LockableItem : MonoBehaviour
{
    [Header("位置锁定设置")]
    [Tooltip("当物品接近此物体的位置时会被锁定")]
    public Transform triggerTransform;
    
    [Tooltip("触发锁定的距离阈值")]
    public float lockTriggerDistance = 1.0f;
    
    [Tooltip("触发位置的Y轴偏移")]
    public float triggerYOffset = 0f;
    
    [Header("锁定位置设置")]
    [Tooltip("锁定位置相对于触发位置的Y轴偏移")]
    public float lockYOffset = 0f;
    
    [Tooltip("移动到锁定位置的速度")]
    public float moveToLockSpeed = 2.0f;
    
    [Header("锁定旋转设置")]
    [Tooltip("锁定后是否使用目标物体的旋转")]
    public bool useTargetRotation = true;
    
    [Tooltip("锁定时的相对旋转偏转（相对于目标物体的旋转）")]
    public Vector3 relativeRotationOffset = Vector3.zero;
    
    [Header("距离限制设置")]
    [Tooltip("允许移动的最大距离")]
    public float maxMoveDistance = 5.0f;
    
    [Tooltip("超出距离后是否立即返回")]
    public bool snapBackImmediately = true;
    
    [Tooltip("返回原位置的速度（如果不立即返回）")]
    public float returnSpeed = 2.0f;
    
    [Header("脚本控制")]
    [Tooltip("锁定后是否禁用MagnetizableObject脚本")]
    public bool disableMagnetizableOnLock = true;
    
    // 私有变量
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    public bool isLocked = false;
    private bool isReturning = false;
    private bool isMovingToLock = false;
    private Vector3 targetLockPosition;
    private Quaternion targetLockRotation;
    private Rigidbody rb;
    private Coroutine moveToLockCoroutine;
    private MagnetizableObject magnetizableObject; 

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        magnetizableObject = GetComponent<MagnetizableObject>();
    }

    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        CheckPositionLock();
        CheckDistanceLimit();
        
        if (isReturning && !snapBackImmediately)
        {
            ReturnToOriginalPosition();
        }
    }

    /// 检查是否应该锁定位置
    private void CheckPositionLock()
    {
        if (isLocked || isMovingToLock) return;
        if (triggerTransform == null) return;
        
        // 计算带偏移的触发位置
        Vector3 triggerPositionWithOffset = GetTriggerPositionWithOffset();
        
        // 计算与触发位置的距离
        float distanceToTrigger = Vector3.Distance(transform.position, triggerPositionWithOffset);
        
        // 如果距离足够近，开始移动到锁定位置
        if (distanceToTrigger <= lockTriggerDistance)
        {
            StartMovingToLock();
        }
    }
    /// 获取带偏移的触发位置
    private Vector3 GetTriggerPositionWithOffset()
    {
        if (triggerTransform == null) return Vector3.zero;
        
        return new Vector3(
            triggerTransform.position.x,
            triggerTransform.position.y + triggerYOffset,
            triggerTransform.position.z
        );
    }

    /// 开始移动到锁定位置
    private void StartMovingToLock()
    {
        if (triggerTransform == null) return;
        
        // 计算锁定位置：X和Z与触发位置相同，Y轴加上偏移
        targetLockPosition = new Vector3(
            triggerTransform.position.x,
            triggerTransform.position.y + lockYOffset,
            triggerTransform.position.z
        );
        
        // 计算锁定旋转
        targetLockRotation = CalculateTargetLockRotation();
        
        isMovingToLock = true;
        
        // 停止物理运动
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        
        // 禁用MagnetizableObject脚本
        DisableMagnetizableObject();
        
        // 开始移动到锁定位置的协程
        if (moveToLockCoroutine != null)
            StopCoroutine(moveToLockCoroutine);
        moveToLockCoroutine = StartCoroutine(MoveToLockPosition());
        
        Debug.Log("开始移动到锁定位置");
    }

    /// 计算目标锁定旋转
    private Quaternion CalculateTargetLockRotation()
    {
        if (useTargetRotation)
        {
            // 使用目标物体的旋转加上相对偏转
            return triggerTransform.rotation * Quaternion.Euler(relativeRotationOffset);
        }
        else
        {
            // 使用自定义旋转（保持原有行为）
            return Quaternion.Euler(relativeRotationOffset);
        }
    }

    /// 平滑移动到锁定位置的协程
    private IEnumerator MoveToLockPosition()
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;
        float journey = 0f;
        
        while (journey < 1f)
        {
            journey += Time.deltaTime * moveToLockSpeed;
            
            // 平滑移动位置
            transform.position = Vector3.Lerp(startPosition, targetLockPosition, journey);
            
            // 平滑旋转到目标旋转
            transform.rotation = Quaternion.Slerp(startRotation, targetLockRotation, journey);
            
            yield return null;
        }
        
        // 确保最终位置和旋转准确
        transform.position = targetLockPosition;
        transform.rotation = targetLockRotation;
        
        // 完成锁定
        isMovingToLock = false;
        isLocked = true;
        
        Debug.Log("物品已锁定到目标位置");
    }

    /// 检查是否超出移动距离限制
    private void CheckDistanceLimit()
    {
        if (isLocked || isMovingToLock) return;
        
        float currentDistance = Vector3.Distance(transform.position, originalPosition);
        
        if (currentDistance > maxMoveDistance)
        {
            if (snapBackImmediately)
            {
                // 立即返回原位置
                ReturnToOriginalPositionImmediately();
            }
            else
            {
                // 标记为正在返回
                isReturning = true;
            }
        }
        else
        {
            isReturning = false;
        }
    }

    /// 立即返回原位置
    private void ReturnToOriginalPositionImmediately()
    {
        transform.position = originalPosition;
        transform.rotation = originalRotation;
        
        // 重置物理状态
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        Debug.Log("物品已强制返回原位置");
    }

    /// 平滑返回原位置
    private void ReturnToOriginalPosition()
    {
        transform.position = Vector3.Lerp(transform.position, originalPosition, returnSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, originalRotation, returnSpeed * Time.deltaTime);
        
        // 如果已经很接近原位置，停止返回
        if (Vector3.Distance(transform.position, originalPosition) < 0.1f && 
            Quaternion.Angle(transform.rotation, originalRotation) < 1f)
        {
            transform.position = originalPosition;
            transform.rotation = originalRotation;
            isReturning = false;
        }
    }
    public void UnlockItem()
    {
        if (isLocked || isMovingToLock)
        {
            // 停止移动协程
            if (moveToLockCoroutine != null)
            {
                StopCoroutine(moveToLockCoroutine);
                moveToLockCoroutine = null;
            }
            
            isLocked = false;
            isMovingToLock = false;
            
            if (rb != null)
            {
                rb.isKinematic = false;
            }
            
            // 解锁时重新启用MagnetizableObject脚本
            EnableMagnetizableObject();
            
            Debug.Log("物品已解锁");
        }
    }

    /// 禁用MagnetizableObject脚本
    private void DisableMagnetizableObject()
    {
        if (disableMagnetizableOnLock && magnetizableObject != null)
        {
            magnetizableObject.SetLockableItemActive(false);
            Debug.Log("已禁用MagnetizableObject脚本的响应");
        }
    }

    /// 启用MagnetizableObject脚本
    private void EnableMagnetizableObject()
    {
        if (magnetizableObject != null)
        {
            magnetizableObject.SetLockableItemActive(true);
            Debug.Log("已启用MagnetizableObject脚本的响应");
        }
    }

    public void SetTriggerTransform(Transform newTriggerTransform)
    {
        triggerTransform = newTriggerTransform;
    }

    public void SetTriggerYOffset(float newTriggerYOffset)
    {
        triggerYOffset = newTriggerYOffset;
    }

    public void SetLockYOffset(float newLockYOffset)
    {
        lockYOffset = newLockYOffset;
    }

    public void SetUseTargetRotation(bool useTarget)
    {
        useTargetRotation = useTarget;
    }

    public void SetRelativeRotationOffset(Vector3 newRelativeRotationOffset)
    {
        relativeRotationOffset = newRelativeRotationOffset;
    }

    public void ForceLockImmediately()
    {
        if (triggerTransform == null) return;
        
        // 停止移动协程
        if (moveToLockCoroutine != null)
        {
            StopCoroutine(moveToLockCoroutine);
            moveToLockCoroutine = null;
        }
        
        // 计算锁定位置
        Vector3 lockedPosition = new Vector3(
            triggerTransform.position.x,
            triggerTransform.position.y + lockYOffset,
            triggerTransform.position.z
        );
        
        // 计算锁定旋转 - 使用目标物体的旋转加上相对偏转
        Quaternion lockedRotation = CalculateTargetLockRotation();
        
        // 立即设置位置和旋转
        transform.position = lockedPosition;
        transform.rotation = lockedRotation;
        
        // 停止物理运动
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        
        isMovingToLock = false;
        isLocked = true;
        
        // 禁用MagnetizableObject脚本
        DisableMagnetizableObject();
        
        Debug.Log("物品已强制立即锁定");
    }

    /// 在Scene视图中绘制辅助线
    private void OnDrawGizmosSelected()
    {
        // 绘制触发位置
        if (triggerTransform != null)
        {
            // 绘制带偏移的触发位置
            Vector3 triggerPositionWithOffset = GetTriggerPositionWithOffset();
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(triggerPositionWithOffset, lockTriggerDistance);
            
            // 绘制原始触发位置（无偏移）
            Gizmos.color = new Color(1f, 0.5f, 0f); // 橙色
            Gizmos.DrawWireSphere(triggerTransform.position, 0.1f);
            
            // 绘制从原始触发位置到带偏移触发位置的线
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(triggerTransform.position, triggerPositionWithOffset);
            
            // 绘制锁定位置
            Vector3 lockedPosition = new Vector3(
                triggerTransform.position.x,
                triggerTransform.position.y + lockYOffset,
                triggerTransform.position.z
            );
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(lockedPosition, Vector3.one * 0.3f);
            
            // 绘制从触发位置到锁定位置的线
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(triggerPositionWithOffset, lockedPosition);
            
            // 计算锁定旋转
            Quaternion lockedRotation;
            if (useTargetRotation)
            {
                lockedRotation = triggerTransform.rotation * Quaternion.Euler(relativeRotationOffset);
            }
            else
            {
                lockedRotation = Quaternion.Euler(relativeRotationOffset);
            }
            
            // 绘制锁定旋转方向
            Vector3 direction = lockedRotation * Vector3.forward;
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(lockedPosition, lockedPosition + direction * 0.5f);
            
            // 绘制目标物体旋转方向（如果使用目标物体旋转）
            if (useTargetRotation)
            {
                Vector3 targetDirection = triggerTransform.rotation * Vector3.forward;
                Gizmos.color = new Color(1f, 0f, 1f, 0.5f); // 半透明洋红色
                Gizmos.DrawLine(triggerTransform.position, triggerTransform.position + targetDirection * 0.7f);
                
                // 绘制相对偏转的方向
                if (relativeRotationOffset != Vector3.zero)
                {
                    Vector3 offsetDirection = (triggerTransform.rotation * Quaternion.Euler(relativeRotationOffset)) * Vector3.forward;
                    Gizmos.color = new Color(0.5f, 0f, 1f, 0.7f); // 半透明紫色
                    Gizmos.DrawLine(lockedPosition, lockedPosition + offsetDirection * 0.6f);
                }
            }
        }
        
        // 绘制移动范围
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Application.isPlaying ? originalPosition : transform.position, maxMoveDistance);
        
        // 在游戏运行时，绘制初始位置和旋转的指示
        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(originalPosition, Vector3.one * 0.2f);
            
            // 绘制初始旋转方向
            Vector3 direction = originalRotation * Vector3.forward;
            Gizmos.DrawLine(originalPosition, originalPosition + direction * 0.5f);
        }
    }
}