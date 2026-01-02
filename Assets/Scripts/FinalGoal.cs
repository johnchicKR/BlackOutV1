using UnityEngine;
using System.Collections; // [필수] 코루틴(시간지연)을 쓰기 위해 필요

public class FinalGoal : MonoBehaviour
{
    [Header("Animation Settings")]
    public Animator animator; // 애니메이터 컴포넌트 연결
    public string triggerName = "Clear"; // 애니메이터 파라미터 이름 (Trigger)
    public float delayTime = 2.0f; // 애니메이션이 끝날 때까지 기다릴 시간 (초)

    [Header("Sound (Optional)")]
    public AudioClip clearSound;

    private bool isEnded = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 플레이어고 + 아직 안 끝났고 + 클리어 조건(적,레버)을 만족했으면
        if (collision.CompareTag("Player") && !isEnded)
        {
            if (GameManager.instance != null && GameManager.instance.CheckConditions())
            {
                // 코루틴 시작 (애니메이션 재생 후 대기)
                StartCoroutine(ProcessClearSequence());
            }
            else
            {
                Debug.Log("⛔ 아직 클리어 조건을 달성하지 못했습니다!");
            }
        }
    }

    // 애니메이션 -> 대기 -> 클리어창 순서로 실행하는 함수
    IEnumerator ProcessClearSequence()
    {
        isEnded = true; // 중복 실행 방지

        // 1. 애니메이션 실행 명령
        if (animator != null)
        {
            animator.SetTrigger(triggerName);
        }

        // 2. 효과음 재생
        if (clearSound != null)
        {
            AudioSource.PlayClipAtPoint(clearSound, transform.position);
        }

        Debug.Log("✨ 클리어 애니메이션 재생 중...");

        // 3. 설정한 시간만큼 기다림 (애니메이션 길이만큼)
        yield return new WaitForSeconds(delayTime);

        // 4. 시간이 지나면 클리어 창 띄우기
        if (GameManager.instance != null)
        {
            GameManager.instance.FinalStageClear();
        }
    }
}