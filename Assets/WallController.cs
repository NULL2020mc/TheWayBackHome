using UnityEngine;

public class Walltroller : MonoBehaviour
{
    [Header("门对象引用")]
    public GameObject leftDoor;    // 左门对象
    public GameObject rightDoor;   // 右门对象
    
    [Header("目标位置引用")]
    public Transform leftDoorOpenTarget;  // 左门开启目标位置
    public Transform rightDoorOpenTarget; // 右门开启目标位置
    
    [Header("移动设置")]
    public float moveSpeed = 2f;       // 门移动的速度
    
    [Header("SunController引用")]
    public SunController sunController; // SunController脚本引用
    
    // 门的初始位置
    private Vector3 leftDoorStartPos;
    private Vector3 rightDoorStartPos;
    
    // 门的目标位置
    private Vector3 leftDoorTargetPos;
    private Vector3 rightDoorTargetPos;
    
    // 当前门的状态
    private bool isOpen = false;
    
    void Start()
    {
        // 记录门的初始位置
        if (leftDoor != null)
        {
            leftDoorStartPos = leftDoor.transform.position;
            leftDoorTargetPos = leftDoorStartPos;
        }
        
        if (rightDoor != null)
        {
            rightDoorStartPos = rightDoor.transform.position;
            rightDoorTargetPos = rightDoorStartPos;
        }
        
        // 如果没有手动分配SunController，尝试自动查找
        if (sunController == null)
        {
            sunController = FindObjectOfType<SunController>();
        }
        
        // 警告检查
        if (leftDoor == null || rightDoor == null)
        {
            Debug.LogWarning("请确保左右门对象已分配给StoneDoorController脚本");
        }
        
        if (leftDoorOpenTarget == null || rightDoorOpenTarget == null)
        {
            Debug.LogWarning("请确保左右门开启目标位置已分配");
        }
        
        if (sunController == null)
        {
            Debug.LogWarning("未找到SunController脚本，请手动分配");
        }
    }
    
    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        // 检查SunController是否存在
        if (sunController == null) return;
        
        // 根据白天/黑夜状态控制门的开关
        if (sunController.isDay && !isOpen)
        {
            OpenDoors();
        }
        else if (!sunController.isDay && isOpen)
        {
            CloseDoors();
        }
        
        // 平滑移动门到目标位置
        MoveDoorsSmoothly();
    }
    
    // 打开门
    void OpenDoors()
    {
        if (leftDoor != null && leftDoorOpenTarget != null)
        {
            leftDoorTargetPos = leftDoorOpenTarget.position;
        }
        
        if (rightDoor != null && rightDoorOpenTarget != null)
        {
            rightDoorTargetPos = rightDoorOpenTarget.position;
        }
        
        isOpen = true;
    }
    
    // 关闭门
    void CloseDoors()
    {
        if (leftDoor != null)
        {
            leftDoorTargetPos = leftDoorStartPos;
        }
        
        if (rightDoor != null)
        {
            rightDoorTargetPos = rightDoorStartPos;
        }
        
        isOpen = false;
    }
    
    // 平滑移动门
    void MoveDoorsSmoothly()
    {
        if (leftDoor != null)
        {
            leftDoor.transform.position = Vector3.Lerp(
                leftDoor.transform.position, 
                leftDoorTargetPos, 
                moveSpeed * Time.deltaTime
            );
        }
        
        if (rightDoor != null)
        {
            rightDoor.transform.position = Vector3.Lerp(
                rightDoor.transform.position, 
                rightDoorTargetPos, 
                moveSpeed * Time.deltaTime
            );
        }
    }
    
    // 在Inspector中显示调试信息（可选）
    void OnDrawGizmosSelected()
    {
        // 绘制初始位置
        Gizmos.color = Color.red;
        if (leftDoor != null)
        {
            Gizmos.DrawWireCube(leftDoorStartPos, Vector3.one * 0.5f);
        }
        if (rightDoor != null)
        {
            Gizmos.DrawWireCube(rightDoorStartPos, Vector3.one * 0.5f);
        }
        
        // 绘制开启目标位置
        Gizmos.color = Color.green;
        if (leftDoorOpenTarget != null)
        {
            Gizmos.DrawWireCube(leftDoorOpenTarget.position, Vector3.one * 0.5f);
            if (leftDoor != null)
                Gizmos.DrawLine(leftDoorStartPos, leftDoorOpenTarget.position);
        }
        if (rightDoorOpenTarget != null)
        {
            Gizmos.DrawWireCube(rightDoorOpenTarget.position, Vector3.one * 0.5f);
            if (rightDoor != null)
                Gizmos.DrawLine(rightDoorStartPos, rightDoorOpenTarget.position);
        }
    }
}