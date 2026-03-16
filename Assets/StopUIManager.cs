using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StopUIManager : MonoBehaviour
{
    public GameObject stopPanel;   // ��������ĸ�����һ�������� Panel �Լ���
    public Button continueButton;
    public Button restartButton;
    public Button exitButton;

    private void Awake()
    {
        // ȷ����ʼʱ�����ص�
        if (stopPanel != null)
            stopPanel.SetActive(false);

        // �󶨰�ť�¼�
        if(continueButton != null)
            continueButton.onClick.AddListener(OnContinueClicked);

        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GlobalDataManager.isStop = true;
            ShowStopUI();
        }
    }

    /// <summary>
    /// ��ʾ�������棬����ͣ��Ϸ
    /// </summary>
    public void ShowStopUI()
    {
        if (stopPanel != null)
            stopPanel.SetActive(true);

        // ��ͣʱ�䣨����㲻����ͣ������ɾ����һ�У�
        Time.timeScale = 0f;
    }

    public void OnContinueClicked()
    {
        Time.timeScale = 1f;
        if (stopPanel != null)
            stopPanel.SetActive(false);
        GlobalDataManager.isStop = false;
    }

    public void OnRestartClicked()
    {
        // �ָ�ʱ�䣬�ټ��ص�ǰ����
        Time.timeScale = 1f;
        GlobalDataManager.isStop = false;
        Scene current = SceneManager.GetActiveScene();
        GlobalDataManager.currentLevel = GlobalDataManager.lastLevel;
        SceneManager.LoadScene(current.name);
    }

    public void OnExitClicked()
    {
        // �ָ�ʱ�䣬�ټ������˵�
        Time.timeScale = 1f;
        GlobalDataManager.isStop = false;
        GlobalDataManager.currentLevel = 1;
        GlobalDataManager.lastLevel = 1;
        SceneManager.LoadScene("mainMenu");
    }
}