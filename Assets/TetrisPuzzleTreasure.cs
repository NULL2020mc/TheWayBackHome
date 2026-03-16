using UnityEngine;

public class TetrisPuzzleTreasure : MonoBehaviour
{
    [Header("玩家检测")]
    public float detectionRange = 3f;
    public LayerMask playerLayerMask;   // 可以留空，用 Tag 查找
    public KeyCode interactKey = KeyCode.E;

    [Header("动画（Legacy Animation 组件）")]
    public Animation chestAnimation;    // 拖 Chest_Animated (Animation) 进来
    public string openAnimationName = "Chest_Open_Close";  // 动画剪辑的名字
    [Range(0f, 1f)]
    public float openNormalizedTime = 0.5f; // 播到动画的多少比例时停止（0.5 = 播到一半）

    [Header("玩家对象")]
    public PlayerHealth playerMaxHealth;
    public PlayerController playerAttack;

    private bool _isPlayerInRange;
    public bool _isOpened;
    private Transform _player;
    private Coroutine _openRoutine;
    public LockEventListener tetrisPuzzle;
    
    private bool _hasMoved = false;

    void Reset()
    {
        interactKey = KeyCode.E;
        detectionRange = 3f;
        openAnimationName = "Chest_Open_Close";
        openNormalizedTime = 0.5f;
    }

    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if (_isOpened) return;
        
        // 修改部分：当拼图消失时，宝箱向上移动3单位
        if ((tetrisPuzzle == null || tetrisPuzzle.hasDisappeared) && !_hasMoved)
        {
            // 将宝箱向上移动3个单位
            transform.position += Vector3.up * 3.2f;
            _hasMoved = true; // 标记为已移动，避免重复移动
        }

        if (!tetrisPuzzle.hasDisappeared) return;

        CheckPlayerInRange();

        if (_isPlayerInRange && Input.GetKeyDown(interactKey))
        {
            if (_openRoutine == null)
            {
                _openRoutine = StartCoroutine(OpenChestOnce());
            }
        }
    }

    /// 用球形范围检测玩家在不在附近
    void CheckPlayerInRange()
    {
        _isPlayerInRange = false;
        _player = null;

        // 优先用 LayerMask
        if (playerLayerMask != 0)
        {
            Collider[] hits = Physics.OverlapSphere(
                transform.position,
                detectionRange,
                playerLayerMask,
                QueryTriggerInteraction.Collide);

            if (hits.Length > 0)
            {
                _isPlayerInRange = true;
                _player = hits[0].transform;
            }
        }
        else
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                float dist = Vector3.Distance(transform.position, playerObj.transform.position);
                if (dist <= detectionRange)
                {
                    _isPlayerInRange = true;
                    _player = playerObj.transform;
                }
            }
        }
    }

    System.Collections.IEnumerator OpenChestOnce()
    {
        _isOpened = true;
        GlobalDataManager.currentLevel ++;
        GlobalDataManager.sound.Play();

        if (chestAnimation == null)
        {
            chestAnimation = GetComponent<Animation>();
        }

        if (chestAnimation == null)
        {
            Debug.LogError("[宝箱] 没有 Animation 组件！");
            yield break;
        }

        AnimationState state = chestAnimation[openAnimationName];
        if (state == null)
        {
            Debug.LogError($"[宝箱] 找不到动画剪辑：{openAnimationName}");
            yield break;
        }

        // 从头开始播放
        state.speed = 1f;
        state.normalizedTime = 0f;
        chestAnimation.Play(openAnimationName);

        // 计算要停在第几秒：length * openNormalizedTime
        float targetTime = Mathf.Clamp01(openNormalizedTime) * state.length;

        while (state.time < targetTime)
        {
            yield return null; 
        }

        state.speed = 0f;
        state.time = targetTime;
        chestAnimation.Sample(); // 采样到当前帧

        Debug.Log("[宝箱] 打开并保持打开（已在脚本里暂停动画）。");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}