using UnityEngine;
using System.Collections;

public class PuzzleChest : MonoBehaviour
{
    [Header("解谜对象设置")]
    [Tooltip("需要监控的四个解谜对象")]
    public LockableItem[] puzzleItems = new LockableItem[4];
    
    [Header("宝箱移动设置")]
    [Tooltip("宝箱移动的目标位置")]
    public Transform targetPosition;
    
    [Tooltip("移动到目标位置的速度")]
    public float moveSpeed = 2.0f;
    
    [Tooltip("移动到目标位置的旋转速度")]
    public float rotateSpeed = 1.0f;
    
    [Header("移动效果设置")]
    [Tooltip("移动时是否使用平滑过渡")]
    public bool useSmoothMovement = true;
    
    [Tooltip("移动时的曲线（可选）")]
    public AnimationCurve movementCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    
    [Header("事件设置")]
    [Tooltip("解谜完成时是否自动移动宝箱")]
    public bool autoMoveOnComplete = true;
    
    [Tooltip("解谜完成后是否禁用宝箱的碰撞体")]
    public bool disableColliderOnComplete = true;
    
    // 私有变量
    private Vector3 originalChestPosition;
    private Quaternion originalChestRotation;
    private bool isPuzzleCompleted = false;
    private bool isChestMoving = false;
    private Coroutine moveChestCoroutine;
    private Collider chestCollider;
    
    // 事件委托
    public delegate void PuzzleCompleteAction();
    public event PuzzleCompleteAction OnPuzzleComplete;
    
    public delegate void ChestMoveAction();
    public event ChestMoveAction OnChestMoveStart;
    public event ChestMoveAction OnChestMoveComplete;

    void Start()
    {
        // 记录宝箱初始位置和旋转
        originalChestPosition = transform.position;
        originalChestRotation = transform.rotation;
        
        // 获取碰撞体组件
        chestCollider = GetComponent<Collider>();
        
        // 验证设置
        ValidateSettings();
        
        // 开始监控解谜对象
        StartMonitoringPuzzleItems();
    }

    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        // 如果解谜已完成或宝箱正在移动，则不需要检查
        if (isPuzzleCompleted || isChestMoving) return;
        
        // 检查所有解谜对象是否都已完成
        CheckPuzzleCompletion();
    }

    /// 验证脚本设置
    private void ValidateSettings()
    {
        if (puzzleItems.Length != 4)
        {
            Debug.LogWarning("PuzzleChest: 建议设置恰好4个解谜对象，当前数量: " + puzzleItems.Length);
        }
        
        int validItemsCount = 0;
        for (int i = 0; i < puzzleItems.Length; i++)
        {
            if (puzzleItems[i] != null)
            {
                validItemsCount++;
            }
            else
            {
                Debug.LogError("PuzzleChest: 第 " + i + " 个解谜对象未设置!");
            }
        }
        
        if (validItemsCount == 0)
        {
            Debug.LogError("PuzzleChest: 未设置任何解谜对象!");
        }
        
        if (targetPosition == null)
        {
            Debug.LogWarning("PuzzleChest: 目标位置未设置!");
        }
    }

    /// 开始监控解谜对象
    private void StartMonitoringPuzzleItems()
    {
        Debug.Log("开始监控 " + puzzleItems.Length + " 个解谜对象");
    }

    /// 检查解谜是否完成
    private void CheckPuzzleCompletion()
    {
        bool allCompleted = true;
        int completedCount = 0;
        
        for (int i = 0; i < puzzleItems.Length; i++)
        {
            if (puzzleItems[i] != null)
            {
                if (puzzleItems[i].isLocked)
                {
                    completedCount++;
                }
                else
                {
                    allCompleted = false;
                }
            }
        }
        
        if (allCompleted && completedCount > 0)
        {
            CompletePuzzle();
        }
    }

    /// 解谜完成时的处理
    private void CompletePuzzle()
    {
        isPuzzleCompleted = true;
        Debug.Log("所有解谜对象已完成! 解谜成功!");
        GlobalDataManager.currentLevel ++;
        GlobalDataManager.sound.Play();
        
        // 触发解谜完成事件
        OnPuzzleComplete?.Invoke();
        
        // 自动移动宝箱
        if (autoMoveOnComplete)
        {
            MoveChestToTarget();
        }
        
        // 禁用碰撞体
        if (disableColliderOnComplete && chestCollider != null)
        {
            chestCollider.enabled = false;
        }
    }

    /// 移动宝箱到目标位置
    public void MoveChestToTarget()
    {
        if (targetPosition == null)
        {
            Debug.LogError("PuzzleChest: 无法移动宝箱，目标位置未设置!");
            return;
        }
        
        if (isChestMoving)
        {
            Debug.LogWarning("PuzzleChest: 宝箱已经在移动中!");
            return;
        }
        
        // 停止可能正在运行的协程
        if (moveChestCoroutine != null)
        {
            StopCoroutine(moveChestCoroutine);
        }
        
        // 开始移动协程
        moveChestCoroutine = StartCoroutine(MoveChestCoroutine());
    }

    /// 移动宝箱的协程
    private IEnumerator MoveChestCoroutine()
    {
        isChestMoving = true;
        
        // 触发移动开始事件
        OnChestMoveStart?.Invoke();
        
        Debug.Log("开始移动宝箱到目标位置");
        
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;
        float journey = 0f;
        
        while (journey < 1f)
        {
            journey += Time.deltaTime * moveSpeed;
            
            float curveValue = useSmoothMovement ? movementCurve.Evaluate(journey) : journey;
            
            // 平滑移动位置
            transform.position = Vector3.Lerp(startPosition, targetPosition.position, curveValue);
            
            // 平滑旋转到目标旋转
            transform.rotation = Quaternion.Slerp(startRotation, targetPosition.rotation, curveValue);
            
            yield return null;
        }
        
        // 确保最终位置和旋转准确
        transform.position = targetPosition.position;
        transform.rotation = targetPosition.rotation;
        
        // 完成移动
        isChestMoving = false;
        
        // 触发移动完成事件
        OnChestMoveComplete?.Invoke();
        
        Debug.Log("宝箱移动完成");
    }

    public void ResetChest()
    {
        // 停止移动协程
        if (moveChestCoroutine != null)
        {
            StopCoroutine(moveChestCoroutine);
            moveChestCoroutine = null;
        }
        
        // 重置宝箱位置和旋转
        transform.position = originalChestPosition;
        transform.rotation = originalChestRotation;
        
        // 重置状态
        isPuzzleCompleted = false;
        isChestMoving = false;
        
        // 重新启用碰撞体
        if (chestCollider != null)
        {
            chestCollider.enabled = true;
        }
        
        Debug.Log("宝箱已重置");
    }

    public void ForceCompletePuzzle()
    {
        if (!isPuzzleCompleted)
        {
            CompletePuzzle();
        }
    }

    /// 获取解谜完成状态
    public bool IsPuzzleCompleted()
    {
        return isPuzzleCompleted;
    }

    /// 获取宝箱移动状态
    public bool IsChestMoving()
    {
        return isChestMoving;
    }

    /// 获取已完成的解谜对象数量
    public int GetCompletedPuzzleCount()
    {
        int count = 0;
        for (int i = 0; i < puzzleItems.Length; i++)
        {
            if (puzzleItems[i] != null && puzzleItems[i].isLocked)
            {
                count++;
            }
        }
        return count;
    }

    /// 设置目标位置（可通过其他脚本调用）
    public void SetTargetPosition(Transform newTargetPosition)
    {
        targetPosition = newTargetPosition;
    }

    /// 设置移动速度（可通过其他脚本调用）
    public void SetMoveSpeed(float newMoveSpeed)
    {
        moveSpeed = newMoveSpeed;
    }

    /// 在Scene视图中绘制辅助线
    private void OnDrawGizmosSelected()
    {
        // 绘制解谜对象连接线
        Gizmos.color = Color.blue;
        for (int i = 0; i < puzzleItems.Length; i++)
        {
            if (puzzleItems[i] != null)
            {
                Gizmos.DrawLine(transform.position, puzzleItems[i].transform.position);
                
                // 在解谜对象位置绘制状态指示器
                Gizmos.color = Application.isPlaying && puzzleItems[i].isLocked ? Color.green : Color.red;
                Gizmos.DrawWireSphere(puzzleItems[i].transform.position, 0.3f);
                Gizmos.color = Color.blue;
            }
        }
        
        // 绘制目标位置
        if (targetPosition != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(targetPosition.position, Vector3.one * 0.5f);
            Gizmos.DrawLine(transform.position, targetPosition.position);
            
            // 绘制目标旋转方向
            Vector3 direction = targetPosition.rotation * Vector3.forward;
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(targetPosition.position, targetPosition.position + direction * 1f);
        }
        
        // 在游戏运行时，绘制初始位置指示
        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(originalChestPosition, Vector3.one * 0.3f);
        }
    }
}