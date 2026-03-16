using UnityEngine;

public class PlayerSpawnController : MonoBehaviour
{
    public Transform playerSpawnPoint;

    void Start()
    {
        if (playerSpawnPoint != null)
        {
            transform.position = playerSpawnPoint.position;
            transform.rotation = playerSpawnPoint.rotation;
        }
        else
        {
            Debug.LogWarning("PlayerSpawnController: û������ playerSpawnPoint��ʹ�����������ʼλ�á�");
        }
    }
}
