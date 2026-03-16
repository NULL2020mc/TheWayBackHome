using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoidToDieDesert : MonoBehaviour
{
    [SerializeField]
    public PlayerController player;
    public PlayerHealth health;
    // Start is called before the first frame update
    private bool dying = false;
    void Start()
    {
        if(player == null)
        {
            player = FindAnyObjectByType<PlayerController>();
        }
        if(health == null)
        {
            health = FindAnyObjectByType<PlayerHealth>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(player.transform.position.y < 60)
        {
            if (dying)
            {
                return;
            }
            health.Die();
            dying = true;
        }
    }
}
