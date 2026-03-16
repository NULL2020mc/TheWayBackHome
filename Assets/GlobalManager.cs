using UnityEngine;

public class GlobalDataManager : MonoBehaviour
{
    // 单例实例
    private static GlobalDataManager _instance;
    
    // 公共字段 - 可以根据需要添加更多字段
    public static int currentLevel = 1;
    public static int lastLevel = 1;
    public static bool isStop = false;
    public static AudioSource sound;
    
    // 单例属性 - 确保全局只有一个实例
    public static GlobalDataManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // 查找场景中是否已存在实例
                _instance = FindObjectOfType<GlobalDataManager>();
                
                // 如果不存在，创建新的GameObject并添加组件
                if (_instance == null)
                {
                    GameObject gameObject = new GameObject("GlobalDataManager");
                    _instance = gameObject.AddComponent<GlobalDataManager>();
                    DontDestroyOnLoad(gameObject);
                }
            }
            return _instance;
        }
    }
    
    void Awake()
    {
        // 确保单例模式
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject);
            sound = GetComponent<AudioSource>();// 设置为1920x1080的全屏模式，并尝试使用60Hz的刷新率
            Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow, new RefreshRate(){ numerator = 60, denominator = 1 });
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }
        else
        {
            // 如果已存在实例，销毁新创建的对象
            if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
        
    }
}