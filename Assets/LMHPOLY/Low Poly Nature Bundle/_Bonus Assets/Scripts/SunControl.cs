using UnityEngine;
using TMPro;

public class SunController : MonoBehaviour
{
    [Header("太阳设置")]
    public float rotateSensitivity = 2f;
    public Vector3 targetRotation = new(0, 180, 0);
    public float angleTolerance = 5f;
    public bool rotateClockwise = true; // 顺时针/逆时针切换

    [Header("昼夜状态")]
    public bool isDay = true; // 新增：太阳在世界下半时为false，上半时为true

    void Start()
    {
        UpdateDayNightStatus(); // 初始化昼夜状态
    }

    void Update()
    {
        // 关键修改1：解除操控限制（无论是否达标、是否在范围，都能按R键操控）
        ControlSunByRKey();

        // 新增：更新昼夜状态
        UpdateDayNightStatus();
    }

    /// <summary>
    /// 按住R键操控太阳（独立提取，随时可用）
    /// </summary>
    void ControlSunByRKey()
    {
        if (Input.GetKey(KeyCode.R))
        {
            float rotateDir = rotateClockwise ? -1f : 1f;
            // 3D绕Y轴/2D绕Z轴（根据场景选择，默认3D）
            transform.Rotate(0, rotateDir * rotateSensitivity * Time.deltaTime * 30f, 0);
            // 2D场景替换为：transform.Rotate(0, 0, rotateDir * rotateSensitivity * Time.deltaTime * 30f);
        }
    }


    /// <summary>
    /// 新增：根据太阳角度更新昼夜状态
    /// </summary>
    void UpdateDayNightStatus()
    {
        // 获取太阳的Y轴旋转角度（0-360度）
        float sunAngle = transform.eulerAngles.y;
        
        // 将角度标准化到0-360范围内
        sunAngle = (sunAngle % 360 + 360) % 360;
        
        // 判断太阳在世界的位置：
        // 0-180度：上半部分（白天）
        // 180-360度：下半部分（黑夜）
        isDay = sunAngle >= 180f;
    }

    // 以下方法不变
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 targetForward = Quaternion.Euler(targetRotation) * Vector3.forward;
        Gizmos.DrawLine(transform.position, transform.position + targetForward * 5f);
    }
}