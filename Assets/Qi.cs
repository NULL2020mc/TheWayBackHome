using UnityEngine;

[RequireComponent(typeof(Transform))]
public class SmoothMouseDrag : MonoBehaviour
{
    [Header("水平面参数")]
    [Tooltip("场景地面的基准Y轴高度")]
    public float minYHeight = 0f;
    
    [Tooltip("物体被控制时的最低悬浮高度（相对于地面）")]
    public float floatHeight = 0.3f;

    [Header("跟随参数")]
    [Tooltip("基础跟随力（越大移动越灵敏）")]
    public float baseFollowForce = 100f;
    
    [Tooltip("近距离增强推力（解决卡顿）")]
    public float proximityBoost = 50f;
    
    [Tooltip("最大跟随速度（防止物体飞脱）")]
    public float maxSpeed = 15f;
    
    [Tooltip("鼠标目标点的高度偏移（叠加在悬浮高度上）")]
    public float heightOffset = 0.5f;

    [Header("碰撞设置")]
    [Tooltip("玩家所在图层（需提前创建\"Player\"图层）")]
    public LayerMask playerLayer;
    
    [Tooltip("跟随状态下忽略的场景图层（如装饰）")]
    public LayerMask ignoreLayers;

    [Header("放下设置")]
    [Tooltip("放下时的减速系数")]
    public float dropDeceleration = 8f;
    
    [Tooltip("最大操控距离")]
    public float maxControlDistance = 20f;
    
    [Tooltip("射线检测相机（默认主相机）")]
    public Camera mainCamera;

    // 内部状态变量
    private Rigidbody _targetRb;
    private MagnetizableObject _targetObj;
    private Vector3 _mouseWorldPos;
    private bool _isDragging = false;
    private int _originalLayer;
    private Collider _targetCollider;
    private Collider _playerCollider;

    private void Awake()
    {
        // 自动获取主相机
        if (mainCamera == null)
            mainCamera = Camera.main;
        
        // 获取玩家碰撞体（用于碰撞忽略）
        _playerCollider = GetComponent<Collider>();
        if (_playerCollider == null)
            Debug.LogWarning("警告：玩家对象未添加碰撞体，可能导致跟随卡顿！");
    }

    private void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!_isDragging)
                TrySelectObject(); // 第一次点击：选中物体
            else
                DropObject(); // 第二次点击：放下物体
        }

        // 拖拽中：更新鼠标目标点并让物体跟随
        if (_isDragging && _targetRb != null)
        {
            UpdateMouseTargetPosition();
            ApplyFollowForce();
        }
    }

    /// 尝试选中物体（检测可操控性和距离）
    private void TrySelectObject()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        // 射线检测时忽略玩家和指定图层
        int detectLayers = ~(playerLayer | ignoreLayers);
        
        if (Physics.Raycast(ray, out RaycastHit hit, maxControlDistance, detectLayers))
        {
            _targetObj = hit.collider.GetComponent<MagnetizableObject>();
            _targetRb = hit.collider.GetComponent<Rigidbody>();
            _targetCollider = hit.collider.GetComponent<Collider>();

            // 验证物体是否可操控
            if (_targetObj != null && _targetObj.IsActive && _targetRb != null && _targetCollider != null)
            {
                _originalLayer = _targetObj.gameObject.layer; // 保存原始图层
                EnableCollisionIgnore(true); // 启用碰撞忽略
                // 通知物体：被选中，忽略重力并设置水平面参数
                _targetObj.ResetState(minYHeight, floatHeight);
                _isDragging = true;
                Debug.Log($"选中物体：{_targetObj.name}（已忽略重力）");
            }
        }
    }

    private void UpdateMouseTargetPosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        int detectLayers = ~(playerLayer | ignoreLayers);
        
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, detectLayers))
        {
            // 计算基础目标点（鼠标点击点 + 高度偏移）
            Vector3 tempPos = hit.point + Vector3.up * heightOffset;
            
            // 强制约束Y轴：不低于地面 + 悬浮高度
            float minAllowedY = minYHeight + floatHeight;
            tempPos.y = Mathf.Max(tempPos.y, minAllowedY);
            
            _mouseWorldPos = tempPos;
        }
    }

    /// 施加跟随力（让物体向鼠标目标点移动）
    private void ApplyFollowForce()
    {
        Vector3 direction = _mouseWorldPos - _targetRb.position;
        float distanceToTarget = direction.magnitude;
        direction = direction.normalized;

        // 动态增强近距离推力（避免卡墙/卡角落）
        float finalForce = baseFollowForce;
        if (distanceToTarget < 1f)
            finalForce += proximityBoost * (1 - distanceToTarget);

        // 施加力（考虑物体质量，确保轻重物体手感一致）
        _targetRb.AddForce(direction * finalForce * _targetRb.mass * Time.deltaTime, ForceMode.Force);

        // 限制最大速度（防止失控）
        if (_targetRb.velocity.magnitude > maxSpeed)
            _targetRb.velocity = _targetRb.velocity.normalized * maxSpeed;
    }

    /// 放下物体（恢复重力和碰撞）
    private void DropObject()
    {
        // 恢复碰撞设置
        EnableCollisionIgnore(false);
        _targetObj.gameObject.layer = _originalLayer;
        
        // 减速处理（让物体平稳过渡）
        _targetRb.velocity *= (1 - dropDeceleration * Time.deltaTime);
        
        // 通知物体：已放下，启用重力
        _targetObj.MarkAsDropped(minYHeight, floatHeight);

        // 重置状态
        _isDragging = false;
        _targetRb = null;
        _targetObj = null;
        _targetCollider = null;
        Debug.Log("物体已放下（已启用重力）");
    }

    /// 启用/禁用碰撞忽略（解决物体黏附玩家问题）
    private void EnableCollisionIgnore(bool enable)
    {
        // 忽略与玩家的碰撞
        if (_targetCollider != null && _playerCollider != null)
            Physics.IgnoreCollision(_targetCollider, _playerCollider, enable);

        // 忽略指定图层（如场景装饰）
        if (enable)
            _targetObj.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
    }

    // 调试可视化：绘制鼠标目标点和水平面
    private void OnDrawGizmos()
    {
        if (_isDragging && _targetRb != null)
        {
            // 鼠标目标点（绿色）
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_mouseWorldPos, 0.3f);
            Gizmos.DrawLine(_targetRb.position, _mouseWorldPos);
            
            // 水平面参考线（黄色）
            Gizmos.color = Color.yellow;
            Vector3 planeCenter = new Vector3(_mouseWorldPos.x, minYHeight + floatHeight, _mouseWorldPos.z);
            Gizmos.DrawWireCube(planeCenter, new Vector3(4, 0.01f, 4));
        }
    }
}