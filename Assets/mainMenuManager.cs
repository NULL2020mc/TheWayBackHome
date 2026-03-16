using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("��Ϸ�����������֣������ Build Settings ���һ��")]
    public string gameSceneName = "GameScene";

    public void OnPlayButtonClicked()
    {
        // ������Ϸ������
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnExitButtonClicked()
    {
        // �ڱ༭�����˳���Ч��ֻ���ڴ�������Ϸ����Ч
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}