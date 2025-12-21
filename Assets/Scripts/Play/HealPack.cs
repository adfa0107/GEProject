using UnityEngine;
using UnityEngine.Events;

public class HealPack : MonoBehaviour
{
    [Header("Heal Settings")]
    [Tooltip("회복할 체력의 양")]
    public int healAmount = 20;

    [Header("Effect (Optional)")]
    [Tooltip("회복 시 재생할 소리 (없으면 비워두세요)")]
    public AudioClip pickupSound;
    [Tooltip("회복 시 생성할 파티클 효과 (없으면 비워두세요)")]
    public GameObject pickupEffect;

    // 플레이어와 충돌했을 때 호출됨 (Trigger 충돌)
    private void OnTriggerEnter(Collider other)
    {
        // 충돌한 대상이 플레이어인지 확인 (Tag 사용)
        if (other.CompareTag("Player"))
        {
            // 플레이어 오브젝트에서 PlayerHealth 컴포넌트를 가져옴
            Health playerHealth = other.GetComponent<Health>();

            if (playerHealth != null)
            {
                // 체력이 가득 차지 않았을 때만 회복하고 아이템을 소모하려면 조건 추가 가능
                // if (playerHealth.currentHealth < playerHealth.maxHealth)

                // 체력 회복 함수 호출
                playerHealth.HealHP(healAmount);

                // (선택) 소리 재생
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                // (선택) 파티클 효과 생성
                if (pickupEffect != null)
                {
                    Instantiate(pickupEffect, transform.position, Quaternion.identity);
                }

                // 힐팩 오브젝트 삭제 (소모됨)
                Destroy(gameObject);
            }
        }
    }
}