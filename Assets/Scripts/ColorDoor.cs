using UnityEngine;

public class ColorDoor : MonoBehaviour
{
    [Header("Door Settings")]
    // 인스펙터에서 이 문이 무슨 색인지 설정
    public PlayerInventory.KeyColor doorColor;

    [Header("Sound")]
    public AudioClip openSound;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 플레이어와 충돌했을 때만 작동
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerInventory inventory = collision.gameObject.GetComponent<PlayerInventory>();

            if (inventory != null)
            {
                // 해당 색깔의 키가 있는지 확인
                if (HasKey(inventory))
                {
                    OpenDoor();
                }
                else
                {
                    Debug.Log($"⛔ 문이 잠겨있습니다. {doorColor} 색깔 키카드가 필요합니다.");
                }
            }
        }
    }

    // 인벤토리를 뒤져서 맞는 키가 있는지 확인하는 함수
    bool HasKey(PlayerInventory inventory)
    {
        switch (doorColor)
        {
            case PlayerInventory.KeyColor.Red: return inventory.hasRed;
            case PlayerInventory.KeyColor.Blue: return inventory.hasBlue;
            case PlayerInventory.KeyColor.Green: return inventory.hasGreen;
            case PlayerInventory.KeyColor.Yellow: return inventory.hasYellow;
            case PlayerInventory.KeyColor.Pink: return inventory.hasPink;
            default: return false;
        }
    }

    void OpenDoor()
    {
        if (openSound != null)
        {
            // PlayClipAtPoint를 쓰면 문이 사라져도 소리는 끝까지 나옵니다!
            AudioSource.PlayClipAtPoint(openSound, transform.position);
        }

        Debug.Log($"🔓 {doorColor} 문이 열렸습니다!");

        // 1. 물리 충돌 끄기 (이제 지나갈 수 있음!)
        GetComponent<Collider2D>().enabled = false;

        // 2. 시각적 피드백 (반투명하게 만들기)
        // 아예 안 보이게 하려면 gameObject.SetActive(false); 를 쓰세요.
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color color = sr.color;
            color.a = 0.5f; // 알파값을 0.5로 (흐릿하게)
            sr.color = color;
        }

        // (선택) 문이 열리는 소리 재생 등을 여기에 추가
    }
}