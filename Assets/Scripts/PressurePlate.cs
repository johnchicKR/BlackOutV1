using UnityEngine;
using System.Collections;

public class PressurePlate : MonoBehaviour
{
    [Header("Settings")]
    public GameObject targetObject;
    public bool isPermanent = true;

    [Header("Shake Effect Settings")]
    public float shakeDuration = 2.0f;
    public float shakeMagnitude = 0.05f;

    [Header("Visual (Optional)")]
    public Sprite pressedSprite;
    private Sprite defaultSprite;
    private SpriteRenderer sr;

    [Header("Sound Settings")]
    [Range(0f, 1f)]
    public float soundVolume = 1.0f; // 볼륨은 공통으로 사용

    [Space(10)] // 인스펙터에서 한 줄 띄우기
    public AudioClip pressSound; // 1. 밟는 소리
    [Range(0.5f, 3.0f)]
    public float pressSoundSpeed = 1.0f; // [변경] 밟는 소리 속도 따로!

    [Space(10)]
    public AudioClip breakSound; // 2. 흔들리는 소리
    [Range(0.5f, 3.0f)]
    public float breakSoundSpeed = 1.0f; // [변경] 흔들리는 소리 속도 따로!

    // 내부 변수들
    private Vector3 targetInitialPos;
    private bool isOperating = false;
    private bool hasTriggered = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) defaultSprite = sr.sprite;

        if (targetObject != null)
        {
            targetInitialPos = targetObject.transform.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isOperating && (!isPermanent || !hasTriggered))
        {
            // ▼▼▼ [적용 1] 밟는 소리 + 밟는 속도(pressSoundSpeed) 사용 ▼▼▼
            PlaySoundCustom(pressSound, transform.position, soundVolume, pressSoundSpeed);
            // ▲▲▲

            StartCoroutine(ProcessActivation());
        }
    }

    IEnumerator ProcessActivation()
    {
        isOperating = true;
        if (isPermanent) hasTriggered = true;

        if (sr != null && pressedSprite != null) sr.sprite = pressedSprite;

        Debug.Log("쿠쿠쿵... (파이프가 흔들립니다)");

        // ▼▼▼ [적용 2] 흔들리는 소리 + 흔들리는 속도(breakSoundSpeed) 사용 ▼▼▼
        if (breakSound != null && targetObject != null)
        {
            PlaySoundCustom(breakSound, targetObject.transform.position, soundVolume, breakSoundSpeed);
        }
        // ▲▲▲

        float elapsed = 0.0f;
        while (elapsed < shakeDuration)
        {
            if (targetObject == null) yield break;

            Vector3 randomPoint = targetInitialPos + Random.insideUnitSphere * shakeMagnitude;
            targetObject.transform.position = randomPoint;

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 흔들림 끝, 파이프 제거
        if (targetObject != null)
        {
            targetObject.transform.position = targetInitialPos;
            targetObject.SetActive(false);
            Debug.Log("쾅! (파이프 사라짐)");
        }

        if (!isPermanent) isOperating = false;
    }

    // 커스텀 사운드 재생 함수 (그대로 유지)
    void PlaySoundCustom(AudioClip clip, Vector3 position, float volume, float pitch)
    {
        if (clip == null) return;

        GameObject go = new GameObject("TempAudio_Plate");
        go.transform.position = position;

        AudioSource source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;

        source.Play();
        Destroy(go, clip.length / pitch);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isPermanent)
        {
            StopAllCoroutines();
            isOperating = false;

            if (targetObject != null)
            {
                targetObject.SetActive(true);
                targetObject.transform.position = targetInitialPos;
            }

            if (sr != null && defaultSprite != null) sr.sprite = defaultSprite;
        }
    }
}