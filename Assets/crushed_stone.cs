using UnityEngine;
using System.Collections;

public class PuzzleStone : MonoBehaviour
{
    [Header("石头设置")]
    public float triggerRange = 3f; 
    public float disappearDelay = 5f; 
    
    [Header("震动设置")]
    public float shakeIntensity = 0.1f; 
    public float shakeDuration = 0.3f; 
    
    private Transform player; 
    private Rigidbody stoneRigidbody; 
    private Vector3 originalPosition; 
    private bool isPlayerInRange = false; 
    private int pressCount = 0; 
    private bool isPuzzleSolved = false; 
    private bool isShaking = false; 

    void Start()
    {
        stoneRigidbody = GetComponent<Rigidbody>();
        
        if (stoneRigidbody == null)
        {
            stoneRigidbody = gameObject.AddComponent<Rigidbody>();
        }
        
        stoneRigidbody.isKinematic = true;
        
        originalPosition = transform.position;
        
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("未找到玩家对象！请确保玩家标签为'Player'");
        }
    }

    void Update()
    {
        if(GlobalDataManager.isStop)
            return;
        if (isPuzzleSolved) return;
        
        CheckPlayerDistance();
        
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E) && !isShaking)
        {
            ProcessStoneInteraction();
        }
    }

    void CheckPlayerDistance()
    {
        if (player == null) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        isPlayerInRange = distanceToPlayer <= triggerRange;
    }

    void ProcessStoneInteraction()
    {
        pressCount++;
        
        StartCoroutine(ShakeStone());
        
        if (pressCount >= 4)
        {
            SolvePuzzle();
        }
    }

    IEnumerator ShakeStone()
    {
        isShaking = true;
        float elapsedTime = 0f;
        Vector3 startPosition = transform.position;

        while (elapsedTime < shakeDuration)
        {
            elapsedTime += Time.deltaTime;
            
            float xOffset = Random.Range(-shakeIntensity, shakeIntensity);
            float zOffset = Random.Range(-shakeIntensity, shakeIntensity);
            
            transform.position = originalPosition + new Vector3(xOffset, 0, zOffset);
            
            yield return null;
        }
        
        transform.position = originalPosition;
        isShaking = false;
    }

    void SolvePuzzle()
    {
        isPuzzleSolved = true;
        
        stoneRigidbody.isKinematic = false;
        
        Debug.Log("石头谜题已解决！石头将在 " + disappearDelay + " 秒后消失");
        
        StartCoroutine(DisappearAfterDelay());
    }

    IEnumerator DisappearAfterDelay()
    {
        yield return new WaitForSeconds(disappearDelay);
        
        gameObject.SetActive(false);
        
        Debug.Log("石头已消失");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerRange);
    }
}