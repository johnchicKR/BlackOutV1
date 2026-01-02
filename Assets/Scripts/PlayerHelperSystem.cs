using UnityEngine;
using UnityEngine.UI;

// ▼▼▼ [추가] 이 스크립트를 쓰려면 AudioSource가 무조건 있어야 한다고 강제함 ▼▼▼
[RequireComponent(typeof(AudioSource))]
public class PlayerHelperSystem : MonoBehaviour
{
    [Header("Settings")]
    public GameObject helperProjectilePrefab;
    public int maxHelpers = 3;

    [Header("UI Settings")]
    public GameObject[] helperIcons;

    [Header("Sound")]
    public AudioClip getSound;
    public AudioClip shootSound;
    public AudioClip errorSound;

    [Range(0f, 5f)]
    public float shootVolume = 1.0f; // 이제 1.0만 해도 충분히 클 겁니다.

    private int currentCount = 0;

    // ▼▼▼ [추가] 내 몸에 붙은 스피커(AudioSource)를 가져올 변수 ▼▼▼
    private AudioSource audioSource;

    void Start()
    {
        // 내 몸에 있는 오디오 소스 가져오기
        audioSource = GetComponent<AudioSource>();
        UpdateUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryUseHelper();
        }
    }

    public void AddHelper()
    {
        if (currentCount < maxHelpers)
        {
            currentCount++;
            UpdateUI();
            // 획득 소리도 2D로 크게 재생
            if (getSound != null) audioSource.PlayOneShot(getSound);
            Debug.Log($"조력자 획득! 현재: {currentCount}개");
        }
    }

    void TryUseHelper()
    {
        if (currentCount > 0)
        {
            currentCount--;
            UpdateUI();

            Instantiate(helperProjectilePrefab, transform.position, Quaternion.identity);

            // ▼▼▼ [변경] PlayOneShot 사용 (거리 무시, 원본 크기 재생) ▼▼▼
            if (shootSound != null)
            {
                audioSource.PlayOneShot(shootSound, shootVolume);
            }
            // ▲▲▲
        }
        else
        {
            // 에러 소리도 2D로 재생
            if (errorSound != null) audioSource.PlayOneShot(errorSound);
            Debug.Log("조력자가 없습니다!");
        }
    }

    void UpdateUI()
    {
        for (int i = 0; i < helperIcons.Length; i++)
        {
            if (i < currentCount) helperIcons[i].SetActive(true);
            else helperIcons[i].SetActive(false);
        }
    }
}