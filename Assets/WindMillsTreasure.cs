using UnityEngine;

public class MoveOnPuzzleComplete : MonoBehaviour
{
    [Header("解谜物品引用")]
    public FenceController puzzleItem; // 需要监听的解谜物品
    
    [Header("移动设置")]
    public Transform targetPosition; // 目标位置
    public float moveDuration = 1.5f; // 移动持续时间
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1); // 移动曲线
    
    [Header("旋转设置 (可选)")]
    public bool rotateToTarget = false; // 是否旋转到目标方向
    public Transform targetRotation; // 目标旋转方向
    public float rotationDuration = 1f; // 旋转持续时间
    
    [Header("移动后设置")]
    public bool disableColliderAfterMove = false; // 移动后是否禁用碰撞体
    public bool destroyAfterMove = false; // 移动后是否销毁物体
    public float destroyDelay = 0f; // 销毁延迟时间
    
    // 状态变量
    private bool hasMoved = false;
    private bool isMoving = false;
    private Vector3 startPos;
    private Quaternion startRot;
    private float moveTimer = 0f;
    private Collider objectCollider;
    
    void Start()
    {
        // 获取碰撞体组件
        if (disableColliderAfterMove)
        {
            objectCollider = GetComponent<Collider>();
        }
        
        // 验证必要组件
        if (puzzleItem == null)
        {
            Debug.LogError("MoveOnPuzzleComplete: 未分配解谜物品引用!", this);
        }
        
        if (targetPosition == null)
        {
            Debug.LogError("MoveOnPuzzleComplete: 未分配目标位置!", this);
        }
    }
    
    void Update()
    {
        // 如果已经移动过或正在移动，直接返回
        if (hasMoved || isMoving) return;
        
        // 检查解谜是否完成
        if (puzzleItem != null && puzzleItem.IsLocked())
        {
            StartMovement();
            GlobalDataManager.currentLevel += 2;
            GlobalDataManager.sound.Play();
        }
    }
    
    void StartMovement()
    {
        isMoving = true;
        hasMoved = true;
        startPos = transform.position;
        startRot = transform.rotation;
        moveTimer = 0f;
        
        Debug.Log($"开始移动物体: {gameObject.name} 到位置: {targetPosition.position}");
    }
    
    void FixedUpdate()
    {
        if (!isMoving) return;
        
        // 更新移动计时器
        moveTimer += Time.fixedDeltaTime;
        
        // 计算移动进度 (0到1)
        float moveProgress = Mathf.Clamp01(moveTimer / moveDuration);
        float curveValue = moveCurve.Evaluate(moveProgress);
        
        // 应用位置插值
        if (targetPosition != null)
        {
            transform.position = Vector3.Lerp(startPos, targetPosition.position, curveValue);
        }
        
        // 应用旋转插值
        if (rotateToTarget && targetRotation != null)
        {
            float rotationProgress = Mathf.Clamp01(moveTimer / rotationDuration);
            transform.rotation = Quaternion.Lerp(startRot, targetRotation.rotation, rotationProgress);
        }
        
        // 检查移动是否完成
        if (moveTimer >= moveDuration)
        {
            FinishMovement();
        }
    }
    
    void FinishMovement()
    {
        isMoving = false;
        
        // 确保最终位置准确
        if (targetPosition != null)
        {
            transform.position = targetPosition.position;
        }
        
        // 确保最终旋转准确
        if (rotateToTarget && targetRotation != null)
        {
            transform.rotation = targetRotation.rotation;
        }
        
        // 禁用碰撞体
        if (disableColliderAfterMove && objectCollider != null)
        {
            objectCollider.enabled = false;
        }
        
        Debug.Log($"物体移动完成: {gameObject.name}");
        
        // 销毁物体
        if (destroyAfterMove)
        {
            Destroy(gameObject, destroyDelay);
        }
    }
    
    // 手动触发移动（可通过其他脚本调用）
    public void TriggerMove()
    {
        if (!hasMoved && !isMoving)
        {
            StartMovement();
        }
    }
    
    // 重置移动状态（可通过其他脚本调用）
    public void ResetMovement()
    {
        hasMoved = false;
        isMoving = false;
        moveTimer = 0f;
        
        // 重新启用碰撞体
        if (objectCollider != null)
        {
            objectCollider.enabled = true;
        }
    }
    
    // 设置新的目标位置（可通过其他脚本调用）
    public void SetTargetPosition(Transform newTarget)
    {
        targetPosition = newTarget;
    }
    
    // 设置新的解谜物品（可通过其他脚本调用）
    public void SetPuzzleItem(FenceController newPuzzleItem)
    {
        puzzleItem = newPuzzleItem;
        ResetMovement();
    }
    
    // 检查是否已完成移动
    public bool HasMoved()
    {
        return hasMoved;
    }
    
    // 检查是否正在移动
    public bool IsMoving()
    {
        return isMoving;
    }
    
    // 在Inspector中显示调试信息
    void OnDrawGizmosSelected()
    {
        // 绘制起始位置到目标位置的连线
        if (targetPosition != null)
        {
            Gizmos.color = hasMoved ? Color.green : Color.yellow;
            Vector3 currentPos = Application.isPlaying && hasMoved ? startPos : transform.position;
            Gizmos.DrawLine(currentPos, targetPosition.position);
            
            // 在目标位置绘制图标
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(targetPosition.position, Vector3.one * 0.3f);
            
            // 绘制箭头指示方向
            DrawArrow(currentPos, targetPosition.position - currentPos, Gizmos.color);
        }
        
        // 如果分配了解谜物品，绘制连线
        if (puzzleItem != null)
        {
            Gizmos.color = puzzleItem.IsLocked() ? Color.green : Color.white;
            Gizmos.DrawLine(transform.position, puzzleItem.transform.position);
        }
    }
    
    // 绘制箭头辅助函数
    void DrawArrow(Vector3 position, Vector3 direction, Color color, float arrowHeadLength = 0.25f, float arrowHeadAngle = 20.0f)
    {
        Gizmos.color = color;
        Gizmos.DrawRay(position, direction);
        
        Vector3 right = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 + arrowHeadAngle, 0) * new Vector3(0, 0, 1);
        Vector3 left = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 - arrowHeadAngle, 0) * new Vector3(0, 0, 1);
        
        Gizmos.DrawRay(position + direction, right * arrowHeadLength);
        Gizmos.DrawRay(position + direction, left * arrowHeadLength);
    }
}