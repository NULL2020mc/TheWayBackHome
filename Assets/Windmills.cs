using UnityEngine;

public class Windmill : MonoBehaviour
{
    [Header("旋转设置")]
    public float rotationSpeed = 30f; // 旋转速度（度/秒）
    
    [Header("视觉反馈")]
    public Material normalMaterial; // 正常材质
    public Material highlightMaterial; // 高亮材质
    
    [Header("旋转限制")]
    public float maxRotationAngle = 90f; // 最大旋转角度（相对于初始角度）
    
    private bool isRotating = false;
    private Renderer windmillRenderer;
    private float initialRotationY; // 初始Y轴旋转角度
    private Transform playerTransform;
    private bool isAtLimit = false; // 是否已达到旋转限制
    
    void Start()
    {
        // 获取风车的渲染器组件
        windmillRenderer = GetComponent<Renderer>();
        if (windmillRenderer == null)
        {
            windmillRenderer = GetComponentInChildren<Renderer>();
        }
        
        // 记录初始Y轴旋转角度
        initialRotationY = transform.rotation.eulerAngles.y;
    }
    
    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        // 检查玩家是否在交互范围内，如果不在则停止旋转
        CheckPlayerInRange();
        
        // 更新旋转
        if (isRotating && playerTransform != null)
        {
            RotateTowardsPlayer();
        }
        
        // 高亮显示可交互的风车
        UpdateHighlight();
    }
    
    public void StartRotating(Transform player)
    {
        playerTransform = player;
        isRotating = true;
    }
    
    public void StopRotating()
    {
        isRotating = false;
    }
    
    // 新增方法：切换旋转状态
    public void ToggleRotating(Transform player)
    {
        playerTransform = player;
        isRotating = !isRotating;
    }
    
    // 新增方法：检查玩家是否在交互范围内
    private void CheckPlayerInRange()
    {
        if (isRotating && playerTransform != null)
        {
            WindMillsController player = FindObjectOfType<WindMillsController>();
            if (player != null)
            {
                float distance = Vector3.Distance(transform.position, playerTransform.position);
                if (distance > player.interactionDistance)
                {
                    // 玩家已离开交互范围，停止旋转
                    StopRotating();
                    Debug.Log("玩家离开交互范围，风车停止旋转");
                }
            }
        }
    }
    
    private void RotateTowardsPlayer()
    {
        if (playerTransform == null) return;
        
        // 计算从风车指向主角的方向
        Vector3 direction = transform.position - playerTransform.position;
        direction.y = 0; // 保持水平
        
        if (direction != Vector3.zero)
        {
            // 计算目标角度，并加上90度偏移
            float targetAngle = Vector3.SignedAngle(Vector3.forward, direction, Vector3.up) + 90f;
            
            // 转换为相对于初始旋转的角度
            float targetRotationY = initialRotationY + targetAngle;
            
            // 获取当前Y轴旋转角度
            float currentRotationY = transform.rotation.eulerAngles.y;
            
            // 计算旋转方向
            float angleDifference = Mathf.DeltaAngle(currentRotationY, targetRotationY);
            float rotationDirection = Mathf.Sign(angleDifference);
            
            // 计算这一帧应该旋转的角度
            float rotationThisFrame = rotationSpeed * Time.deltaTime;
            
            // 如果距离目标角度小于这一帧的旋转量，直接到达目标角度
            if (Mathf.Abs(angleDifference) <= rotationThisFrame)
            {
                transform.rotation = Quaternion.Euler(
                    transform.rotation.eulerAngles.x, 
                    targetRotationY, 
                    transform.rotation.eulerAngles.z
                );
            }
            else
            {
                // 否则，旋转一个固定角度
                float newRotationY = currentRotationY + rotationDirection * rotationThisFrame;
                
                transform.rotation = Quaternion.Euler(
                    transform.rotation.eulerAngles.x, 
                    newRotationY, 
                    transform.rotation.eulerAngles.z
                );
            }
            
            // 强制确保旋转角度不超过限制
            EnforceRotationLimit();
            
            float currentRelativeAngle = Mathf.DeltaAngle(initialRotationY, transform.rotation.eulerAngles.y);
            Debug.Log($"风车旋转中... 当前相对角度: {currentRelativeAngle}, 绝对角度: {transform.rotation.eulerAngles.y}, 是否在边界: {isAtLimit}");
        }
    }
    
    private void EnforceRotationLimit()
    {
        // 获取当前旋转角度
        float currentRotationY = transform.rotation.eulerAngles.y;
        
        // 计算相对于初始角度的偏移
        float currentOffset = Mathf.DeltaAngle(initialRotationY, currentRotationY);
        
        // 如果超过限制，强制修正到边界
        if (Mathf.Abs(currentOffset) > maxRotationAngle)
        {
            float clampedRotationY = initialRotationY + Mathf.Sign(currentOffset) * maxRotationAngle;
            transform.rotation = Quaternion.Euler(
                transform.rotation.eulerAngles.x, 
                clampedRotationY, 
                transform.rotation.eulerAngles.z
            );
            isAtLimit = true;
            Debug.LogWarning($"强制修正风车旋转角度！当前偏移: {currentOffset}, 限制: ±{maxRotationAngle}");
        }
        else
        {
            isAtLimit = false;
        }
    }
    
    private void UpdateHighlight()
    {
        // 检查是否有玩家在附近
        WindMillsController player = FindObjectOfType<WindMillsController>();
        
        if (player != null && windmillRenderer != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            
            // 如果在交互范围内
            if (distance <= player.interactionDistance)
            {
                // 使用transform.rotation计算当前旋转偏移
                float currentRotationY = transform.rotation.eulerAngles.y;
                float currentOffset = Mathf.DeltaAngle(initialRotationY, currentRotationY);
                
                // 根据当前旋转角度是否超过限制选择材质
                if (Mathf.Abs(currentOffset) > maxRotationAngle)
                {
                    // 超过限制，不显示高亮
                    if (normalMaterial != null)
                        windmillRenderer.material = normalMaterial;
                }
                else
                {
                    if (highlightMaterial != null)
                        windmillRenderer.material = highlightMaterial;
                }
            }
            else
            {
                if (normalMaterial != null)
                    windmillRenderer.material = normalMaterial;
            }
        }
    }
    
    // 在Scene视图中显示交互范围
    void OnDrawGizmosSelected()
    {
        WindMillsController player = FindObjectOfType<WindMillsController>();
        if (player != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, player.interactionDistance);
        }
        
        // 绘制旋转限制范围
        if (Application.isPlaying)
        {
            // 计算限制范围的边界
            float minAngle = initialRotationY - maxRotationAngle;
            float maxAngle = initialRotationY + maxRotationAngle;
            
            // 绘制扇形表示可旋转范围
            DrawRotationRangeGizmo(minAngle, maxAngle);
        }
        else
        {
            // 在编辑模式下也显示限制范围（使用当前初始角度）
            float currentInitialRotation = transform.rotation.eulerAngles.y;
            float minAngle = currentInitialRotation - maxRotationAngle;
            float maxAngle = currentInitialRotation + maxRotationAngle;
            DrawRotationRangeGizmo(minAngle, maxAngle);
        }
    }
    
    // 绘制旋转范围的可视化
    private void DrawRotationRangeGizmo(float minAngle, float maxAngle)
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        
        int segments = 36;
        float radius = 2f;
        Vector3 center = transform.position;
        
        // 绘制扇形
        Vector3 prevPoint = center + Quaternion.Euler(0, minAngle, 0) * Vector3.forward * radius;
        for (int i = 1; i <= segments; i++)
        {
            float angle = Mathf.Lerp(minAngle, maxAngle, (float)i / segments);
            Vector3 nextPoint = center + Quaternion.Euler(0, angle, 0) * Vector3.forward * radius;
            
            Gizmos.DrawLine(center, prevPoint);
            Gizmos.DrawLine(prevPoint, nextPoint);
            
            prevPoint = nextPoint;
        }
        Gizmos.DrawLine(center, prevPoint);
        
        // 绘制边界线
        Gizmos.color = Color.red;
        Vector3 leftBound = center + Quaternion.Euler(0, minAngle, 0) * Vector3.forward * radius * 1.2f;
        Vector3 rightBound = center + Quaternion.Euler(0, maxAngle, 0) * Vector3.forward * radius * 1.2f;
        Gizmos.DrawLine(center, leftBound);
        Gizmos.DrawLine(center, rightBound);
    }
}