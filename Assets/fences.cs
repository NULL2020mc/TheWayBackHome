using UnityEngine;

public class FenceController : MonoBehaviour
{
    [Header("风车引用")]
    public Transform windmill; 
    
    [Header("移动参数")]
    public float maxRotationAngle = 360f; // 风车最大旋转角度
    public float relativeMoveDistance = 5f; // 相对于起始位置的移动距离
    public float movementSpeed = 2f; // 移动速度系数
    public bool lockAtTarget = true; // 到达目标后是否锁定
    
    [Header("移动方向")]
    public MovementAxis movementAxis = MovementAxis.X; // 移动轴
    public bool invertDirection = false; // 是否反转移动方向
    public bool invertRotationDetection = false; // 是否识别另一个旋转方向
    
    [Header("相对目标位置")]
    public float targetRelativeOffset = 3f; // 相对于起始位置的偏移量
    public float positionTolerance = 0.1f; // 位置容差
    
    [Header("依赖设置")]
    public FenceController dependencyFence; // 依赖的栅栏（需要先锁定）
    public bool requireDependency = false; // 是否需要依赖其他栅栏
    
    // 移动轴枚举
    public enum MovementAxis
    {
        X, // 水平移动
        Y, // 垂直移动
        Z  // 前后移动
    }
    
    private Vector3 startPosition; // 栅栏初始位置
    public bool isLocked = false; // 是否已锁定
    private bool isDependencyMet = false; // 依赖条件是否满足
    private float previousRotation; // 风车上一帧的旋转
    private float currentRelativeOffset = 0f; // 当前相对偏移量
    
    void Start()
    {
        // 保存初始位置
        startPosition = transform.position;
        
        // 记录初始旋转角度
        if (windmill != null)
        {
            previousRotation = GetNormalizedRotation(windmill.eulerAngles.y);
        }
        
        currentRelativeOffset = 0f;
        isDependencyMet = !requireDependency; // 如果不需要依赖，默认条件满足
    }
    
    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if (windmill == null || isLocked) return;
        
        // 检查依赖条件
        if (requireDependency && !isDependencyMet)
        {
            CheckDependencyCondition();
            if (!isDependencyMet) return; // 如果依赖条件不满足，直接返回
        }
        
        // 获取风车当前旋转角度（归一化到0-360）
        float currentRotation = GetNormalizedRotation(windmill.eulerAngles.y);
        
        // 计算旋转差值（处理360度绕回的情况）
        float rotationDelta = CalculateRotationDelta(previousRotation, currentRotation);
        
        // 如果启用反转旋转检测，则反转旋转差值
        if (invertRotationDetection)
        {
            rotationDelta = -rotationDelta;
        }
        
        // 根据旋转差值移动栅栏
        MoveFence(rotationDelta);
        
        // 更新前一帧的旋转值
        previousRotation = currentRotation;
        
        // 检查是否到达目标位置
        if (lockAtTarget && Mathf.Abs(currentRelativeOffset - targetRelativeOffset) <= positionTolerance)
        {
            LockFence();
        }
    }
    
    // 检查依赖条件
    void CheckDependencyCondition()
    {
        if (dependencyFence != null && dependencyFence.IsLocked())
        {
            isDependencyMet = true;
            Debug.Log("依赖条件已满足，栅栏开始根据风车移动");
            
            // 重置前一帧的旋转值，避免依赖满足时突然移动
            if (windmill != null)
            {
                previousRotation = GetNormalizedRotation(windmill.eulerAngles.y);
            }
        }
    }
    
    // 获取归一化的旋转角度（0-360）
    float GetNormalizedRotation(float rawRotation)
    {
        return (rawRotation % 360f + 360f) % 360f;
    }
    
    // 计算旋转差值，处理360度绕回
    float CalculateRotationDelta(float previous, float current)
    {
        float delta = current - previous;
        
        // 处理从359度到0度的绕回
        if (delta > 180f)
            delta -= 360f;
        else if (delta < -180f)
            delta += 360f;
            
        return delta;
    }
    
    // 获取移动方向向量
    Vector3 GetDirectionVector()
    {
        Vector3 direction = Vector3.zero;
        
        switch (movementAxis)
        {
            case MovementAxis.X:
                direction = Vector3.right;
                break;
            case MovementAxis.Y:
                direction = Vector3.up;
                break;
            case MovementAxis.Z:
                direction = Vector3.forward;
                break;
        }
        
        // 如果反转方向，取反
        if (invertDirection)
            direction = -direction;
            
        return direction;
    }
    
    // 移动栅栏（基于相对位置）
    void MoveFence(float rotationDelta)
    {
        // 将旋转差值转换为移动距离
        float moveAmount = rotationDelta / maxRotationAngle * relativeMoveDistance * movementSpeed;
        
        // 更新相对偏移量
        currentRelativeOffset += moveAmount;
        
        // 限制相对偏移量范围
        if (lockAtTarget)
        {
            // 确定最小和最大偏移量
            float minOffset = Mathf.Min(0, targetRelativeOffset);
            float maxOffset = Mathf.Max(0, targetRelativeOffset);
            
            currentRelativeOffset = Mathf.Clamp(currentRelativeOffset, minOffset, maxOffset);
        }
        
        // 应用相对位置
        Vector3 direction = GetDirectionVector();
        transform.position = startPosition + direction * currentRelativeOffset;
    }
    
    // 锁定栅栏
    public void LockFence()
    {
        isLocked = true;
        Debug.Log("栅栏已锁定在目标位置");
        
        // 精确设置到目标相对位置
        currentRelativeOffset = targetRelativeOffset;
        Vector3 direction = GetDirectionVector();
        transform.position = startPosition + direction * currentRelativeOffset;
    }
    
    public void UnlockFence()
    {
        isLocked = false;
        Debug.Log("栅栏已解锁");
    }
    
    // 重置栅栏位置和状态
    public void ResetFence()
    {
        isLocked = false;
        isDependencyMet = !requireDependency; // 重置依赖状态
        currentRelativeOffset = 0f;
        transform.position = startPosition;
        
        if (windmill != null)
        {
            previousRotation = GetNormalizedRotation(windmill.eulerAngles.y);
        }
    }
    
    // 强制满足依赖条件（可通过其他脚本调用）
    public void ForceDependencyMet()
    {
        if (!isDependencyMet)
        {
            isDependencyMet = true;
            Debug.Log("依赖条件已强制满足");
            
            // 重置前一帧的旋转值
            if (windmill != null)
            {
                previousRotation = GetNormalizedRotation(windmill.eulerAngles.y);
            }
        }
    }
    
    // 重置依赖条件（可通过其他脚本调用）
    public void ResetDependency()
    {
        if (requireDependency && isDependencyMet)
        {
            isDependencyMet = false;
            Debug.Log("依赖条件已重置");
        }
    }
    
    // 设置目标相对偏移量
    public void SetTargetOffset(float newOffset)
    {
        targetRelativeOffset = newOffset;
    }
    
    // 获取当前相对偏移量
    public float GetCurrentOffset()
    {
        return currentRelativeOffset;
    }
    
    // 获取偏移量进度（0到1）
    public float GetOffsetProgress()
    {
        if (Mathf.Approximately(targetRelativeOffset, 0f))
            return 1f;
            
        return Mathf.Clamp01(currentRelativeOffset / targetRelativeOffset);
    }
    
    // 检查是否已锁定
    public bool IsLocked()
    {
        return isLocked;
    }
    
    // 检查依赖条件是否满足
    public bool IsDependencyMet()
    {
        return isDependencyMet;
    }
    
    // 设置依赖栅栏
    public void SetDependencyFence(FenceController newDependency)
    {
        dependencyFence = newDependency;
        requireDependency = (newDependency != null);
        isDependencyMet = !requireDependency;
    }
    
    // 设置移动轴
    public void SetMovementAxis(MovementAxis newAxis)
    {
        movementAxis = newAxis;
        // 更新位置以反映新的方向
        Vector3 direction = GetDirectionVector();
        transform.position = startPosition + direction * currentRelativeOffset;
    }
    
    // 设置是否反转移动方向
    public void SetInvertDirection(bool invert)
    {
        invertDirection = invert;
        // 更新位置以反映新的方向
        Vector3 direction = GetDirectionVector();
        transform.position = startPosition + direction * currentRelativeOffset;
    }
    
    // 设置是否反转旋转检测
    public void SetInvertRotationDetection(bool invert)
    {
        invertRotationDetection = invert;
    }
    
    // 在Inspector中显示调试信息
    void OnDrawGizmosSelected()
    {
        // 如果在运行状态，使用当前startPosition，否则使用当前位置作为参考
        Vector3 basePosition = Application.isPlaying ? startPosition : transform.position;
        Vector3 direction = GetDirectionVector();
        
        // 绘制起始位置线
        Gizmos.color = Color.green;
        Vector3 startLineDir = GetPerpendicularDirection(direction);
        Gizmos.DrawLine(basePosition + startLineDir * 2f, basePosition - startLineDir * 2f);
        
        // 绘制目标位置线
        Gizmos.color = Color.red;
        Vector3 targetPos = basePosition + direction * (Application.isPlaying ? targetRelativeOffset : targetRelativeOffset);
        Gizmos.DrawLine(targetPos + startLineDir * 2f, targetPos - startLineDir * 2f);
        
        // 绘制当前移动方向
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + direction * 2f);
        
        // 绘制从起始位置到当前位置的连线
        if (Application.isPlaying && currentRelativeOffset != 0f)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(startPosition, transform.position);
        }
        
        // 如果设置了依赖栅栏，绘制连线
        if (requireDependency && dependencyFence != null)
        {
            Gizmos.color = isDependencyMet ? Color.magenta : Color.gray;
            Gizmos.DrawLine(transform.position, dependencyFence.transform.position);
            
            // 在依赖栅栏位置绘制一个小图标
            Gizmos.color = isDependencyMet ? Color.green : Color.red;
            Gizmos.DrawWireCube(dependencyFence.transform.position + Vector3.up * 3f, Vector3.one * 0.5f);
        }
        
        // 显示旋转检测方向
        if (windmill != null)
        {
            Gizmos.color = invertRotationDetection ? Color.cyan : Color.white;
            Gizmos.DrawLine(transform.position, windmill.position);
        }
    }
    
    // 获取垂直于移动方向的向量，用于绘制参考线
    Vector3 GetPerpendicularDirection(Vector3 dir)
    {
        if (dir == Vector3.right || dir == Vector3.left)
            return Vector3.up;
        else if (dir == Vector3.up || dir == Vector3.down)
            return Vector3.right;
        else // forward or back
            return Vector3.up;
    }
}