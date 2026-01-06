using Unity.Cinemachine;
using System.Collections;
using UnityEngine;

public class Vent : MonoBehaviour
{
    [Header("Vent Settings")]
    public Vent connectedVent;
    public bool autoEnter = false;
    public float cooldownTime = 1.0f;

    [Header("Teleport Settings")]
    public float teleportDelay = 1.0f; // 수동 진입 시 대기 시간

    [Header("Sound (Optional)")]
    public AudioClip ventSound;
    [Range(0f, 1f)]
    public float soundVolume = 1.0f;
    [Range(0.5f, 3.0f)]
    public float soundSpeed = 1.0f;

    private bool canUse = true;
    private bool isPlayerInRange = false;
    private GameObject playerObj;

    void Update()
    {
        if (isPlayerInRange && canUse)
        {
            // 자동 진입이거나 키를 눌렀을 때
            if (autoEnter || Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                StartCoroutine(TeleportRoutine());
            }
        }
    }

    IEnumerator TeleportRoutine()
    {
        // 1. 중복 실행 방지
        canUse = false;

        // ▼▼▼ [추가 1] 플레이어 이동 얼리기 (키 입력 차단 & 미끄러짐 방지) ▼▼▼
        // ※ 주의: 'PlayerController'를 님의 실제 이동 스크립트 이름으로 바꾸세요! 
        // (예: PlayerMovement, Player, CharacterControl 등)
        MonoBehaviour playerMoveScript = playerObj.GetComponent<PlayerMovement>();

        if (playerMoveScript != null)
        {
            playerMoveScript.enabled = false; // 이동 스크립트 끄기
        }

        Rigidbody2D rb = playerObj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // 가속도 제거 (제자리에 멈춤)
        }
        // ▲▲▲

        // 2. 소리 재생
        PlaySoundCustom(ventSound, transform.position, soundVolume, soundSpeed);

        // 3. 대기 로직 (자동 진입 아닐 때만)
        if (!autoEnter)
        {
            Debug.Log("수동 진입: 잠시 대기...");

            // 수동일 때만 플레이어를 잠깐 숨김 (연출)
            if (playerObj != null) playerObj.GetComponent<SpriteRenderer>().enabled = false;

            // 설정한 시간만큼 대기 (이때 플레이어는 못 움직임!)
            yield return new WaitForSeconds(teleportDelay);
        }
        else
        {
            Debug.Log("자동 진입: 즉시 이동!");
        }

        // 4. 실제 이동 처리
        if (connectedVent != null && playerObj != null)
        {
            Vector3 positionDifference = connectedVent.transform.position - playerObj.transform.position;
            playerObj.transform.position = connectedVent.transform.position;
            CinemachineCore.OnTargetObjectWarped(playerObj.transform, positionDifference);

            connectedVent.StartCooldown();

            // 숨겼던 플레이어 다시 보이게 하기
            playerObj.GetComponent<SpriteRenderer>().enabled = true;

            Debug.Log("💨 환풍구 이동 완료!");
        }

        // ▼▼▼ [추가 2] 이동 끝났으니 조작 다시 허용! ▼▼▼
        if (playerMoveScript != null)
        {
            playerMoveScript.enabled = true; // 이동 스크립트 다시 켜기
        }
        // ▲▲▲

        // 5. 쿨타임 시작
        StartCooldown();
    }

    void PlaySoundCustom(AudioClip clip, Vector3 position, float volume, float pitch)
    {
        if (clip == null) return;
        GameObject go = new GameObject("TempAudio_Speed");
        go.transform.position = position;
        AudioSource source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.Play();
        Destroy(go, clip.length / pitch);
    }

    public void StartCooldown()
    {
        StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        canUse = false;
        yield return new WaitForSeconds(cooldownTime);
        canUse = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            playerObj = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            playerObj = null;
        }
    }
}