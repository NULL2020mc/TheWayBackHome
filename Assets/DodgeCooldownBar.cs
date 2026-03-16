using UnityEngine;
using UnityEngine.UI;
using TMPro; // �����ʹ�� TextMeshPro ����Ҫ��һ��

public class DodgeCooldownBar : MonoBehaviour
{
    [Header("References")]
    public Slider DodgeSlider;
    public PlayerController playerDodge;
    private void Start()
    {
        if(playerDodge == null)
        {
            playerDodge = FindAnyObjectByType<PlayerController>();
        }
        DodgeSlider.maxValue = playerDodge.dodgeCooldown;
    }

    private void Update()
    {
        DodgeSlider.value = Time.time - playerDodge.lastDodgeTime > playerDodge.dodgeCooldown ? DodgeSlider.maxValue : Time.time - playerDodge.lastDodgeTime;
    }
}
