using UnityEngine;

public class UIRangeTrigger : MonoBehaviour
{
    [Header("UI设置")]
    public GameObject targetUI;  // 需要显示/隐藏的UI对象
    
    [Header("触发范围")]
    public float triggerRange = 5f;  // 触发范围半径
    public bool showGizmos = true;   // 是否在场景中显示范围

    private Transform player;        // 玩家引用

    void Start()
    {
        // 查找玩家对象（假设玩家标签为"Player"）
        player = GameObject.FindGameObjectWithTag("Player").transform;
        
        // 初始隐藏UI
        if (targetUI != null)
            targetUI.SetActive(false);
    }

    void Update()
    {
        if (player == null || targetUI == null) return;
        if (player.GetComponent<PlayerHealth>() != null)
        {
            if (player.GetComponent<PlayerHealth>().isDead)
            {
                targetUI.SetActive(false);
                return;
            }
        }

        // 计算与玩家的距离
        float distance = Vector3.Distance(transform.position, player.position);
        
        // 根据距离显示/隐藏UI
        if (distance <= triggerRange)
        {
            if (!targetUI.activeInHierarchy)
                targetUI.SetActive(true);
        }
        else
        {
            if (targetUI.activeInHierarchy)
                targetUI.SetActive(false);
        }
    }

    // 在Scene视图中绘制触发范围
    void OnDrawGizmosSelected()
    {
        if (!showGizmos) return;
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, triggerRange);
    }
}