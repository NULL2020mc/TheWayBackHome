using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalToDesert : MonoBehaviour
{
    [Header("Settings")]
    public string playerTag = "Player";  // ��� Tag
    public string nextSceneName = "desert"; // ��һ��������

    public bool autoLoad = false;        // true��һ�����л���false����Ҫ����ȷ��
    public KeyCode interactKey = KeyCode.E;

    private bool playerInRange = false;
    private Transform player;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInRange = true;
        player = other.transform;

        if (autoLoad)
        {
            LoadNextScene();
        }
        else
        {
            Debug.Log("��ҽ��봫����Χ���� E ������һ��������");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInRange = false;
        player = null;
    }

    private void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if (!playerInRange || autoLoad) return;

        if (Input.GetKeyDown(interactKey))
        {
            LoadNextScene();
        }
    }

    private void LoadNextScene()
    {
        // ������Լ�һЩ������Ч��������

        // ȷ��ʱ������Ϊ 1����ֹ��֮ǰ��ͣ����
        Time.timeScale = 1f;
        GlobalDataManager.lastLevel = GlobalDataManager.currentLevel;
        SceneManager.LoadScene(nextSceneName);
    }
}
