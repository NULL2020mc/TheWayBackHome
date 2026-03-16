using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class SplashVideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer; // 在Inspector面板中，拖入VideoPlayer组件
    public string nextSceneName = "MainMenu"; // 设置你想要跳转的主场景名称

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        // 取消自动播放，确保我们的流程可控
        videoPlayer.playOnAwake = false;

        // 订阅视频播放完成事件
        videoPlayer.loopPointReached += OnVideoFinished;

        // 开始播放视频
        videoPlayer.Play();
    }

    // 当视频播放完成时，自动调用此方法
    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("开场视频播放完毕，正在切换到主界面...");
        // 切换到下一个场景
        SceneManager.LoadScene(nextSceneName);
    }

    // 可选：增加一个手动跳过的功能（例如，按任意键跳过）
    void Update()
    {
        if (Input.anyKeyDown)
        {
            videoPlayer.Stop(); // 停止播放
            SceneManager.LoadScene(nextSceneName);
        }
    }
}