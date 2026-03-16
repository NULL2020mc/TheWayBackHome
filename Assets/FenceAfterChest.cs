using UnityEngine;

public class TreasureItem : MonoBehaviour
{
    [Header("宝箱引用")]
    public TreasureChest targetChest;
    
    [Header("移动设置")]
    public float moveDistance = 1f;
    public float moveSpeed = 2f;

    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private bool _hasMoved;
    private bool _isMoving;

    void Start()
    {
        _startPosition = transform.position;
        _targetPosition = _startPosition + Vector3.down * moveDistance;
        
        if (targetChest == null)
            targetChest = FindObjectOfType<TreasureChest>();
    }

    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if (targetChest != null && targetChest._isOpened && !_hasMoved)
        {
            _isMoving = true;
        }

        if (_isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, moveSpeed * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, _targetPosition) < 0.01f)
            {
                transform.position = _targetPosition;
                _hasMoved = true;
                _isMoving = false;
            }
        }
    }

    public void ResetPosition()
    {
        transform.position = _startPosition;
        _hasMoved = false;
        _isMoving = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 startPos = Application.isPlaying ? _startPosition : transform.position;
        Gizmos.DrawLine(startPos, startPos + Vector3.down * moveDistance);
        Gizmos.DrawWireCube(startPos + Vector3.down * moveDistance, Vector3.one * 0.3f);
    }
}