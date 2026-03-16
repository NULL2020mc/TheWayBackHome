using UnityEngine;
using System.Collections.Generic;

public class WindMillsController : MonoBehaviour
{
    [Header("交互设置")]
    public float interactionDistance = 3f; // 交互距离
    public KeyCode interactionKey = KeyCode.E; // 交互按键
    
    private Windmill nearestWindmill; 
    
    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        FindNearestWindmill();
        
        // 检测交互按键按下（改为切换模式）
        if (Input.GetKeyDown(interactionKey) && nearestWindmill != null)
        {
            // 切换旋转状态
            nearestWindmill.ToggleRotating(transform);
        }
    }
    
    void FindNearestWindmill()
    {
        Windmill[] allWindmills = FindObjectsOfType<Windmill>();
        
        Windmill closest = null;
        float closestDistance = Mathf.Infinity;
        
        foreach (Windmill windmill in allWindmills)
        {
            float distance = Vector3.Distance(transform.position, windmill.transform.position);
            
            if (distance <= interactionDistance && distance < closestDistance)
            {
                closest = windmill;
                closestDistance = distance;
            }
        }
        
        nearestWindmill = closest;
    }
    
    // 在Scene视图中绘制交互范围，便于调试
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}