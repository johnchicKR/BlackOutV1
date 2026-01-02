using UnityEngine;
using System.Collections; // [필수] 코루틴(시간 지연) 사용을 위해 필요

public class KeyItem : MonoBehaviour
{
    public PlayerInventory.KeyColor myColor;

    [Header("Pickup Settings")]
    public float pickupDelay = 1.0f; // 생성 후 1초 동안 못 먹음
    private bool canPickup = false;  // 먹을 수 있는 상태인지 체크

    [Header("Sound")]
    public AudioClip pickupSound;
    [Range(0f, 1f)]
    public float soundVolume = 1.0f;

    private void OnEnable()
    {
        // 아이템이 태어나자마자(활성화되자마자) 타이머 시작
        StartCoroutine(EnablePickupRoutine());
    }

    IEnumerator EnablePickupRoutine()
    {
        // 설정한 시간만큼 기다림 (이때는 canPickup이 false라 못 먹음)
        yield return new WaitForSeconds(pickupDelay);

        // 시간이 지나면 먹기 허용
        canPickup = true;
    }

    // [중요] Enter 대신 Stay를 사용!
    // 플레이어가 가만히 서 있는데 아이템이 겹쳐서 생성된 경우,
    // Enter는 처음에만 발동하고 씹힐 수 있지만 Stay는 계속 체크해줍니다.
    private void OnTriggerStay2D(Collider2D collision)
    {
        // 1. 아직 쿨타임 중이면 무시
        if (!canPickup) return;

        if (collision.CompareTag("Player"))
        {
            PlayerInventory inventory = collision.GetComponent<PlayerInventory>();

            if (inventory != null)
            {
                inventory.GetKeyCard(myColor);
                if (pickupSound != null)
                {
                    // 아이템 위치에서 소리를 재생하고 아이템은 사라짐
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);
                }
                Destroy(gameObject);
            }
        }
    }
}