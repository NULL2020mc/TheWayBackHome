using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveProjectile : MonoBehaviour
{
    [Header("Lifetime")]
    public float lifeTime = 5f;             // ����ʱ��

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;      // ײ�� prefab
    public float hitEffectLifeTime = 1f;    // ײ����Ч���ʱ��
    

    public float waveDamage;

    private void Start()
    {
        // �Զ����٣�ûײ���κζ�����
        Destroy(gameObject, lifeTime);
    }

    public void SetDamage(float damage)
    {
        waveDamage = damage;
    }

    
    // �ô�������ʽ�������ڷ��е�����
    private void OnTriggerEnter(Collider other)
    {
        // ���� Tag ���ˣ���ײ���Լ�
        if (other.CompareTag("enermy"))
        {
            SimpleBoss enermy = other.GetComponent<SimpleBoss>();
            if(enermy != null)
            {
                enermy.TakeDamage(waveDamage);
            }

            BossCombat boss = other.GetComponent<BossCombat>();
            if(boss != null)
            {
                boss.TakeDamage(waveDamage);
            }

            BossInForest bossInForest = other.GetComponent<BossInForest>();
            if(bossInForest != null)
            {
                bossInForest.TakeDamage(waveDamage);
            }

            BossOfHell finalBoss = other.GetComponent<BossOfHell>();
            if(finalBoss != null)
            {
                finalBoss.TakeDamage(waveDamage);
            }
            Destroy(gameObject);
        }
    }
    
    void SpawnHitEffect(Vector3 position)
    {
        if (hitEffectPrefab == null) return;

        GameObject hitFx = Instantiate(hitEffectPrefab, position, Quaternion.identity);
        Destroy(hitFx, hitEffectLifeTime);
    }

    private void OnDestroy()
    {
        SpawnHitEffect(transform.position);
    }

    public void levelUp(float amount){
        waveDamage += amount;
    }
}
