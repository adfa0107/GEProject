using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHP = 100;
    public UnityEvent onDie;
    public HealthEvent onHealthChanged; // 체력 변경 시 호출

    private int currentHP;

    [System.Serializable]
    public class HealthEvent : UnityEvent<float> { }

    void Awake()
    {
        currentHP = maxHP;
    }

    void Start()
    {
        // 게임 시작 시 초기 체력(100%)을 UI에 반영
        UpdateHealthUI();
    }


    public void TakeDamage(int amount)
    {
        if (currentHP <= 0) return;

        currentHP -= amount;
        UpdateHealthUI();

        if (currentHP <= 0)
        {
            currentHP = 0;
            UpdateHealthUI();
            Die();
        }
    }

    public void HealHP(int amount)
    {
        currentHP += amount;
        if (currentHP >= maxHP)
        {
            currentHP = maxHP;
        }
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        // 정수 나눗셈 방지를 위해 (float) 형변환 필수
        float ratio = (float)currentHP / maxHP;
        onHealthChanged?.Invoke(ratio);
    }
    void Die()
    {
        onDie?.Invoke();
        // 기본 동작: 그냥 파괴
        Destroy(gameObject);
    }
}
