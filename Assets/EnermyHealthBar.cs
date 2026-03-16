using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    public SimpleBoss boss;
    public Slider bossSlider;

    private void Start()
    {
        if (boss == null)
            boss = FindObjectOfType<SimpleBoss>();

        if (bossSlider == null)
            bossSlider = GetComponent<Slider>();

        if (boss != null && bossSlider != null)
        {
            bossSlider.maxValue = boss.maxHealth;
            bossSlider.value = boss.currentHealth;
        }
    }

    private void Update()
    {
        if (boss == null || bossSlider == null) return;
        bossSlider.value = boss.currentHealth;
    }
}