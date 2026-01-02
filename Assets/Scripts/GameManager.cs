using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Goals")]
    public int totalEnemies = 0;
    public int enemiesLeft = 0;
    public int totalLevers = 0;
    public int leversActivated = 0;

    [Header("UI Sequence Settings")]
    public GameObject clearPanelStep1;
    public GameObject clearPanelStep2;
    public Image darkFadeImage;

    private StatusPanel[] allPanels;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // 1. 적 찾기
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        totalEnemies = enemies.Length;
        enemiesLeft = totalEnemies;

        // 2. 레버 찾기
        Lever[] levers = FindObjectsByType<Lever>(FindObjectsSortMode.None);
        totalLevers = levers.Length;
        leversActivated = 0;

        // 3. 패널 찾기 및 초기화
        allPanels = FindObjectsByType<StatusPanel>(FindObjectsSortMode.None);
        foreach (StatusPanel panel in allPanels)
        {
            // ▼▼▼ [수정된 부분] 이제 인자 없이 호출합니다! ▼▼▼
            panel.SetupPanel();
            // ▲▲▲
        }

        Debug.Log($"게임 시작! 적: {totalEnemies}명 / 레버: {totalLevers}개");
    }

    // ... (나머지 함수들은 기존과 동일하므로 생략해도 되지만, 덮어쓰기 편하게 전체 제공) ...
    public void DecreaseEnemyCount()
    {
        enemiesLeft--;
        RefreshAllPanels();
    }

    public void ActivateLever()
    {
        leversActivated++;
        RefreshAllPanels();
    }

    void RefreshAllPanels()
    {
        foreach (StatusPanel panel in allPanels)
        {
            panel.UpdateDisplay(enemiesLeft, leversActivated);
        }
    }

    public bool CheckConditions()
    {
        return (enemiesLeft <= 0 && leversActivated >= totalLevers);
    }

    public void FinalStageClear()
    {
        Debug.Log("🏆 게임 클리어 시퀀스 시작!");
        StartCoroutine(PlayClearSequence());
    }

    IEnumerator PlayClearSequence()
    {
        Time.timeScale = 0;
        if (clearPanelStep1 != null) clearPanelStep1.SetActive(true);
        yield return new WaitForSecondsRealtime(2.0f);

        if (darkFadeImage != null)
        {
            darkFadeImage.gameObject.SetActive(true);
            float duration = 1.0f;
            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.unscaledDeltaTime;
                float alpha = Mathf.Lerp(0f, 1f, timer / duration);
                Color c = darkFadeImage.color;
                c.a = alpha;
                darkFadeImage.color = c;
                yield return null;
            }
            darkFadeImage.color = new Color(0, 0, 0, 1);
        }
        yield return new WaitForSecondsRealtime(0.5f);
        if (clearPanelStep2 != null) clearPanelStep2.SetActive(true);
    }
}