using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Objects")]
    public GameObject pausePanel;
    public Slider volumeSlider;

    [Header("Settings")]
    public string startSceneName = "StartScene";

    // ▼▼▼ [추가] 시작 볼륨 설정 변수 (기본 0.5) ▼▼▼
    [Range(0f, 1f)]
    public float startVolume = 0.5f;
    // ▲▲▲

    private bool isPaused = false;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);

        // ▼▼▼ [수정] 시작하자마자 소리와 슬라이더를 0.5로 강제 설정 ▼▼▼

        // 1. 실제 게임 소리 크기를 0.5로 설정
        AudioListener.volume = startVolume;

        // 2. 슬라이더 위치도 0.5로 맞춤
        if (volumeSlider != null)
        {
            volumeSlider.value = startVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
        // ▲▲▲
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(startSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("게임 종료!");
        Application.Quit();
    }
}