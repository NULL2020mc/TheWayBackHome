using UnityEngine;

public class DeathTrigger : MonoBehaviour
{
    [Header("死亡触发器设置")]
    public string playerTag = "Player";  // 玩家标签

    private void OnTriggerEnter(Collider other)
    {
        // 检查碰撞的物体是否是玩家
        if (other.CompareTag(playerTag))
        {
            TriggerDeath(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 如果是碰撞体（非触发器）
        if (collision.gameObject.CompareTag(playerTag))
        {
            TriggerDeath(collision.gameObject);
        }
    }

    /// 触发玩家死亡
    private void TriggerDeath(GameObject playerObject)
    {
        // 获取玩家的PlayerHealth组件
        PlayerHealth playerHealth = playerObject.GetComponent<PlayerHealth>();
        
        if (playerHealth != null)
        {
            // 执行死亡方法
            playerHealth.Die();
        }
        else
        {
            Debug.LogWarning($"在玩家对象上未找到PlayerHealth组件: {playerObject.name}");
        }
    }
}