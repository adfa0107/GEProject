using UnityEngine;
using UnityEngine.UI; // 체력 바 UI를 사용할 경우 필요

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Stats")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI (Optional)")]
    public Slider healthSlider; // 체력 바 UI 연결용 (없어도 됨)

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    // 데미지를 입는 함수 (Enemy 스크립트 등에서 호출)
    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log($"Player took {damageAmount} damage. Current HP: {currentHealth}");

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 체력 회복 함수 (아이템 획득 등)
    public void Heal(float healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        Debug.Log($"Player healed {healAmount}. Current HP: {currentHealth}");

        UpdateHealthUI();
    }

    // 체력 바 UI 업데이트
    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth / maxHealth;
        }
    }

    // 사망 처리
    void Die()
    {
        Debug.Log("Player Died!");
        // 여기에 게임 오버 화면 출력이나 씬 재시작 로직 추가 가능

        // 예: 플레이어 오브젝트 비활성화
        // gameObject.SetActive(false); 

        // 또는 파괴 (씬 재로드를 가정할 때)
        // Destroy(gameObject);
    }
}
