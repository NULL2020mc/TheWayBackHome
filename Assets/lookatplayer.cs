using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lookatplayer : MonoBehaviour
{
    public Transform player;
    public Transform targetItem; // 引用的物品
    public Transform alternateView; // 切换后的视角位置和旋转

    [SerializeField]
    public float distance = 6f;
    [SerializeField]
    public float triggerDistance = 3f; // 触发距离
    [SerializeField]
    public float transitionSpeed = 2f; // 过渡速度
    [SerializeField]
    public FenceController fence;

    private bool isInRange = false;
    private bool isTransitioning = false;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private float transitionProgress = 0f;

    // Start is called before the first frame update
    void Start()
    {
        // 保存初始的相机位置和旋转
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        // 检查关键组件是否为空，如果任意一个为空则始终使用正常视角
        if (targetItem == null || alternateView == null || fence == null)
        {
            // 使用正常视角模式
            transform.position = player.position + new Vector3(distance, distance, -2 * distance / 3);
            transform.LookAt(player.position);
            
            // 重置状态
            isInRange = false;
            isTransitioning = false;
            return;
        }

        // 检查玩家与物品的距离
        float currentDistance = Vector3.Distance(player.position, targetItem.position);
        
        // 判断是否需要切换视角
        if (currentDistance <= triggerDistance && !isInRange && !fence.isLocked)
        {
            // 进入范围，开始切换到特殊视角
            isInRange = true;
            isTransitioning = true;
            transitionProgress = 0f;
            
            // 设置目标位置和旋转为特殊视角
            targetPosition = alternateView.position;
            targetRotation = alternateView.rotation;
        }
        else if (currentDistance > triggerDistance && isInRange)
        {
            // 离开范围，开始切换回正常视角
            isInRange = false;
            isTransitioning = true;
            transitionProgress = 0f;
            
            // 计算正常视角的位置（看向玩家）
            Vector3 normalPosition = player.position + new Vector3(distance, distance, -2 * distance / 3);
            Quaternion normalRotation = Quaternion.LookRotation(player.position - normalPosition);
            
            targetPosition = normalPosition;
            targetRotation = normalRotation;
        }else if (isInRange && fence.isLocked)
        {
            // 栅栏锁定，开始切换回正常视角
            isInRange = false;
            isTransitioning = true;
            transitionProgress = 0f;
            
            // 计算正常视角的位置（看向玩家）
            Vector3 normalPosition = player.position + new Vector3(distance, distance, -2 * distance / 3);
            Quaternion normalRotation = Quaternion.LookRotation(player.position - normalPosition);
            
            targetPosition = normalPosition;
            targetRotation = normalRotation;
        }

        // 处理视角过渡
        if (isTransitioning)
        {
            transitionProgress += Time.deltaTime * transitionSpeed;
            
            // 使用插值平滑过渡
            transform.position = Vector3.Lerp(transform.position, targetPosition, transitionProgress);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, transitionProgress);
            
            // 检查过渡是否完成
            if (transitionProgress >= 1f)
            {
                isTransitioning = false;
                transform.position = targetPosition;
                transform.rotation = targetRotation;
            }
        }
        else if (!isInRange)
        {
            // 正常视角模式
            transform.position = player.position + new Vector3(distance, distance, -2 * distance / 3);
            transform.LookAt(player.position);
        }
        // 如果 isInRange 为 true 且不在过渡中，相机将保持在 alternateView 的位置和旋转
    }
}