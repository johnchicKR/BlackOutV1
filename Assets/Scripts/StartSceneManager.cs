using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections; // 코루틴 사용을 위해 필수

public class StartSceneManager : MonoBehaviour
{
    [Header("UI Objects")]
    public GameObject startScreenObject;
    public GameObject slidePanel;

    [Header("Slide Display")]
    public Image displayImage;
    public Button nextButton;
    public Button prevButton;
    public Button skipButton;

    // ▼▼▼ [추가] 검은색 막 이미지 연결 ▼▼▼
    [Header("Fade Settings")]
    public Image fadeOverlay;      // 아까 만든 검은색 패널
    public float fadeDuration = 0.5f; // 암전되는 속도 (0.5초)

    [Header("Images Data")]
    public Sprite[] storyImages;
    public Sprite[] tutorialImages;

    [Header("Scene Setting")]
    public string mainSceneName = "MainScene";

    private Sprite[] currentImages;
    private int currentIndex = 0;
    private bool isTutorialPhase = false;

    // ▼▼▼ [추가] 페이드 중인지 체크 (중복 클릭 방지) ▼▼▼
    private bool isFading = false;

    void Start()
    {
        if (startScreenObject != null) startScreenObject.SetActive(true);
        if (slidePanel != null) slidePanel.SetActive(false);

        // 시작할 때 페이드 오버레이 확실히 투명하게 초기화
        if (fadeOverlay != null) fadeOverlay.color = new Color(0, 0, 0, 0);
    }

    public void OnClickStartScreen()
    {
        if (startScreenObject != null) startScreenObject.SetActive(false);
        if (slidePanel != null) slidePanel.SetActive(true);

        StartSlideshow(false);
    }

    void StartSlideshow(bool isTutorial)
    {
        isTutorialPhase = isTutorial;
        currentIndex = 0;

        if (isTutorial)
        {
            currentImages = tutorialImages;
            Debug.Log("📘 튜토리얼 시작");
        }
        else
        {
            currentImages = storyImages;
            Debug.Log("📖 스토리 시작");
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        if (currentImages != null && currentImages.Length > 0 && currentIndex < currentImages.Length)
        {
            displayImage.sprite = currentImages[currentIndex];
        }

        if (prevButton != null) prevButton.gameObject.SetActive(currentIndex > 0);
    }

    // [수정됨] Next 버튼 누를 때 페이드 효과 적용
    public void OnClickNext()
    {
        // 페이드 중이면 클릭 무시 (광클 방지)
        if (isFading || currentImages == null) return;

        if (currentIndex < currentImages.Length - 1)
        {
            // 다음 장으로 넘어갈 때: 페이드 효과 실행!
            StartCoroutine(FadeAndNext(currentIndex + 1));
        }
        else
        {
            // 마지막 장이면: 페이드 아웃 하면서 다음 단계로
            StartCoroutine(FadeAndComplete());
        }
    }

    public void OnClickPrev()
    {
        // 이전으로 갈 때도 페이드 효과 쓰고 싶으면 여기도 StartCoroutine(FadeAndNext(currentIndex - 1)) 로 바꾸면 됩니다.
        // 지금은 그냥 즉시 이동 유지
        if (currentIndex > 0)
        {
            currentIndex--;
            UpdateUI();
        }
    }

    public void OnClickSkip()
    {
        if (isFading) return;
        StartCoroutine(FadeAndComplete());
    }

    // ▼▼▼ [핵심] 암전 효과 코루틴 ▼▼▼
    IEnumerator FadeAndNext(int targetIndex)
    {
        isFading = true; // 입력 막기

        // 1. 점점 어두워짐 (Fade In Black)
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadeOverlay.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeOverlay.color = new Color(0, 0, 0, 1f); // 확실하게 검은색

        // 2. 무대 뒤에서 이미지 교체
        currentIndex = targetIndex;
        UpdateUI();

        // 3. 점점 밝아짐 (Fade Out Black)
        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            fadeOverlay.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeOverlay.color = new Color(0, 0, 0, 0f); // 확실하게 투명

        isFading = false; // 입력 풀기
    }

    // 단계 완료(튜토리얼 진입 or 게임 시작) 시 페이드 처리
    IEnumerator FadeAndComplete()
    {
        isFading = true;

        // 어두워짐
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            fadeOverlay.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeOverlay.color = new Color(0, 0, 0, 1f);

        // 로직 처리 (단계 넘김)
        CompleteCurrentPhase();

        // 만약 튜토리얼로 넘어갔다면 다시 밝아져야 함
        if (isTutorialPhase)
        {
            UpdateUI(); // 튜토리얼 첫 이미지 세팅

            timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
                fadeOverlay.color = new Color(0, 0, 0, alpha);
                yield return null;
            }
            fadeOverlay.color = new Color(0, 0, 0, 0f);
        }

        isFading = false;
    }

    void CompleteCurrentPhase()
    {
        if (!isTutorialPhase)
        {
            StartSlideshow(true);
        }
        else
        {
            GoToMainGame();
        }
    }

    void GoToMainGame()
    {
        SceneManager.LoadScene(mainSceneName);
    }
}