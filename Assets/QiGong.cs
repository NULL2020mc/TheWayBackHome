using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class MagnetizableObject : MonoBehaviour
{
    [Header("基础设置")]
    [Tooltip("是否允许被操控")]
    public bool IsActive = true;
    
    [Tooltip("重量系数（越大越难拖动）")]
    [Range(0.5f, 5f)]
    public float weightFactor = 1f;

    [Header("静止检测设置")]
    [Tooltip("最大地面倾斜角度（超过此角度视为非水平面）")]
    public float maxGroundAngle = 10f;
    
    [Tooltip("判定为静止的最大速度（m/s）")]
    public float stableVelocityThreshold = 0.08f;
    
    [Tooltip("稳定后延迟多久冻结（秒）")]
    public float stableDelay = 0.2f;

    // 内部变量
    private float _minYHeight; // 地面基准高度
    private float _floatHeight; // 控制时的悬浮高度
    private float _minAllowedY; // 控制时的最低Y轴（地面+悬浮高度）
    private Rigidbody _rb;
    private bool _isDropped = true; // 初始状态为已放下
    private bool _isOnValidGround = false; // 是否在合格水平面上
    private float _stableTimer = 0f; // 稳定计时
    private bool _isLockableItemActive = true; // LockableItem是否处于活动状态

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        // 初始化刚体设置
        _rb.isKinematic = false;
        _rb.mass *= weightFactor; // 应用重量系数
        _rb.drag = 0.2f; // 轻微线性阻力
        _rb.angularDrag = 0.8f; // 旋转阻力（加速稳定）
        
        // 初始状态：启用重力，允许下落
        _rb.useGravity = true;
    }

    private void Start()
    {
        // 初始化地面高度为当前位置
        _minYHeight = transform.position.y;
        _floatHeight = 0.5f; // 默认悬浮高度
        _minAllowedY = _minYHeight + _floatHeight;
    }

    private void FixedUpdate()
    {
        // 如果LockableItem处于非活动状态，则不响应任何操作
        if (!_isLockableItemActive) return;
        
        if (!_isDropped)
        {
            // 控制中：强制忽略重力，且限制在水平面上方
            _rb.useGravity = false;
            ClampYPositionWhenControlling();
        }
        else
        {
            // 放置后：启用重力，允许下落
            _rb.useGravity = true;
            CheckStableOnGround();
        }
    }

    /// 控制时：确保物体不低于水平面
    private void ClampYPositionWhenControlling()
    {
        if (transform.position.y < _minAllowedY)
        {
            // 施加向上的力，将物体推回水平面上方（物理方式，更自然）
            Vector3 upForce = Vector3.up * 60f * _rb.mass * Time.fixedDeltaTime;
            _rb.AddForce(upForce, ForceMode.Force);
        }
    }

    /// 放置后：检测是否在水平面静止
    private void CheckStableOnGround()
    {
        // 速度大于阈值 → 未静止，重置计时
        if (_rb.velocity.magnitude > stableVelocityThreshold)
        {
            _stableTimer = 0f;
            return;
        }

        // 静止且在合格水平面上 → 开始计时
        if (_isOnValidGround)
        {
            _stableTimer += Time.fixedDeltaTime;
            if (_stableTimer >= stableDelay)
            {
                FreezeObject(); // 冻结物体
            }
        }
        else
        {
            _stableTimer = 0f; // 不在合格地面，重置计时
        }
    }

    /// 碰撞检测：判断是否在合格水平面上
    private void OnCollisionStay(Collision collision)
    {
        if (!_isDropped) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            // 计算碰撞面与竖直方向的夹角（越小越水平）
            float angle = Vector3.Angle(contact.normal, Vector3.up);
            if (angle <= maxGroundAngle)
            {
                _isOnValidGround = true;
                return;
            }
        }
        _isOnValidGround = false;
    }

    // 离开碰撞时重置地面状态
    private void OnCollisionExit(Collision collision)
    {
        _isOnValidGround = false;
    }

    /// 冻结物体（落地静止后调用）
    private void FreezeObject()
    {
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.isKinematic = true; // 冻结运动
        Debug.Log($"{gameObject.name} 已在水平面静止");
    }

    /// 标记物体已被放下（启用重力）
    public void MarkAsDropped(float minY, float floatH)
    {
        // 如果LockableItem处于非活动状态，则不执行放下操作
        if (!_isLockableItemActive) return;
        
        _isDropped = true;
        _minYHeight = minY;
        _floatHeight = floatH;
        _rb.isKinematic = false;
        _rb.useGravity = true; // 放置后强制启用重力
    }

    /// 重置物体状态（被选中时调用，忽略重力）
    public void ResetState(float minY, float floatH)
    {
        // 如果LockableItem处于非活动状态，则不执行重置操作
        if (!_isLockableItemActive) return;
        
        _isDropped = false;
        _isOnValidGround = false;
        _stableTimer = 0f;
        _minYHeight = minY;
        _floatHeight = floatH;
        _minAllowedY = _minYHeight + _floatHeight; // 计算控制时的最低Y轴
        _rb.isKinematic = false;
        _rb.useGravity = false; // 控制时强制忽略重力
        _rb.velocity = Vector3.zero; // 清除残留速度
    }

    public void SetLockableItemActive(bool active)
    {
        _isLockableItemActive = active;
        
        if (!active)
        {
            // 当LockableItem非活动时，强制冻结物体
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.isKinematic = true;
            Debug.Log($"{gameObject.name} 的MagnetizableObject已停止响应");
        }
        else
        {
            // 当LockableItem重新激活时，恢复物理状态
            _rb.isKinematic = false;
            // 根据当前状态设置重力
            _rb.useGravity = _isDropped;
            Debug.Log($"{gameObject.name} 的MagnetizableObject已恢复响应");
        }
    }

    public bool IsLockableItemActive()
    {
        return _isLockableItemActive;
    }
}