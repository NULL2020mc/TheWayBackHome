using UnityEngine;

/// <summary>
/// ��һ����߼����� Boss �ȹ������� Knockback()
/// ʹ�� Rigidbody �ƶ������ڻ����ڼ���� PlayerController
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerKnockback : MonoBehaviour
{
    private Rigidbody rb;
    public Animator animator;

    // ����ƶ��ű����ڻ����ڼ�ᱻ����
    [Header("�ƶ��ű�������ʱ���Զ����ã�")]
    public PlayerController playerController;
    public PlayerHealth playerHealth;

    private bool isKnockback = false;
    private float knockbackTimeRemaining;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // �����û�� Inspector ����ק�����Զ���ͬ�������� PlayerController
        if (playerController == null)
        {
            playerController = GetComponent<PlayerController>();
        }
    }

    private void FixedUpdate()
    {
        if (!isKnockback) return;

        knockbackTimeRemaining -= Time.fixedDeltaTime;
        if (knockbackTimeRemaining <= 0f)
        {
            isKnockback = false;
            SetControlEnabled(true);

            // ���˽��������ˮƽ�ٶȷ�ֹ������
            Vector3 v = rb.velocity;
            v.x = 0f;
            v.z = 0f;
            rb.velocity = v;
        }
    }

    /// <summary>
    /// �����ʩ�ӻ���
    /// </summary>
    /// <param name="direction">��ұ��Ƶķ��򣨵�λ������</param>
    /// <param name="force">���ȣ�VelocityChange��</param>
    /// <param name="duration">���˳���ʱ�䣨�룩</param>
    public void Knockback(Vector3 direction, float force, float duration)
    {
        if (playerController.dodging) return;
        if (direction.sqrMagnitude < 0.001f) return;

        direction.y = 0f;
        direction.Normalize();

        isKnockback = true;
        knockbackTimeRemaining = duration;

        if(!playerHealth.isDead) animator.SetTrigger("knockBack");

        // �ر���ҿ���
        SetControlEnabled(false);

        // �������ǰˮƽ�ٶȣ�����������
        Vector3 v = rb.velocity;
        v.x = 0f;
        v.z = 0f;
        rb.velocity = v;

        // ʹ���ٶȱ仯�ķ�ʽ˲���һ�����������ɴࣩ
        rb.AddForce(direction * force, ForceMode.VelocityChange);
        playerController.isAttacking = false;
        playerController.dodging = false;
    }

    private void SetControlEnabled(bool enabled)
    {
        if (playerController != null)
        {
            playerController.enabled = enabled;
        }
    }
}