using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathUIManager : MonoBehaviour
{
    public GameObject deathPanel;   // ��������ĸ�����һ�������� Panel �Լ���
    public Button restartButton;
    public Button exitButton;

    private void Awake()
    {
        // ȷ����ʼʱ�����ص�
        if (deathPanel != null)
            deathPanel.SetActive(false);

        // �󶨰�ť�¼�
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
    }

    /// <summary>
    /// ��ʾ�������棬����ͣ��Ϸ
    /// </summary>
    public void ShowDeathUI()
    {
        if (deathPanel != null)
            deathPanel.SetActive(true);

        // ��ͣʱ�䣨����㲻����ͣ������ɾ����һ�У�
        Time.timeScale = 0f;
    }

    public void OnRestartClicked()
    {
        // �ָ�ʱ�䣬�ټ��ص�ǰ����
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        GlobalDataManager.currentLevel = GlobalDataManager.lastLevel;
        SceneManager.LoadScene(current.name);
    }

    public void OnExitClicked()
    {
        // �ָ�ʱ�䣬�ټ������˵�
        Time.timeScale = 1f;
        GlobalDataManager.currentLevel = 1;
        GlobalDataManager.lastLevel = 1;
        SceneManager.LoadScene("mainMenu");
    }
}