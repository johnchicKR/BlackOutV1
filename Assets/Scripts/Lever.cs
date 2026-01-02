using UnityEngine;

public class Lever : MonoBehaviour
{
    private bool isActivated = false; // 이미 작동했는지 체크
    private SpriteRenderer sr;

    [Header("Sound")]
    public AudioClip leverSound;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 플레이어가 닿았고 + 아직 작동 안 했다면
        if (collision.CompareTag("Player") && !isActivated)
        {
            ActivateLever();
        }
    }

    void ActivateLever()
    {
        isActivated = true; // 중복 작동 방지

        // 1. 스프라이트 좌우 반전 (당겨진 모습 연출)
        if (sr != null)
        {
            sr.flipX = !sr.flipX;
        }

        if (leverSound != null)
        {
            // 레버 위치에서 소리 꽝!
            AudioSource.PlayClipAtPoint(leverSound, transform.position);
        }

        // 2. 매니저에게 "레버 하나 켰어요!" 보고
        if (GameManager.instance != null)
        {
            // 우리가 만든 '레버 작동(ActivateLever)' 함수를 불러와야 합니다.
            GameManager.instance.ActivateLever();
        }

        // (선택) 레버 당기는 소리 재생
        Debug.Log("레버 작동! (철컥)");
    }
}