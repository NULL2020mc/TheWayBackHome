using UnityEngine;
using UnityEngine.UI;

public class BossHealthUIInForest : MonoBehaviour
{
    public BossInForest boss;
    public Slider bossSlider;

    private void Start()
    {
        if (boss == null)
            boss = FindObjectOfType<BossInForest>();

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
        if(GlobalDataManager.isStop)
            return;
        if (boss == null || bossSlider == null) return;
        bossSlider.value = boss.currentHealth;
    }
}