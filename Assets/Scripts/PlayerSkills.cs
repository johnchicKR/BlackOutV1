using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal; // Light 2D 제어용

public class PlayerSkills : MonoBehaviour
{
    [Header("Ultimate Skill: Roar")]
    // [수정됨] 전체 조명이 아니라, 플레이어 자식으로 달린 'Point Light 2D'를 넣으세요
    public Light2D flashLight;

    public float roarDuration = 3f; // 지속 시간
    public float targetIntensity = 5f; // [수정됨] 국소 조명은 1보다 밝아야 잘 보임 (5 추천)

    private bool isRoaring = false; // 중복 사용 방지

    private void Start()
    {
        // 게임 시작 시 조명이 켜져 있어도 강제로 끕니다. (실수 방지)
        if (flashLight != null)
        {
            flashLight.intensity = 0f;
        }
    }

    void Update()
    {
        // 왼쪽 Shift 키 입력 감지
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isRoaring)
        {
            StartCoroutine(RoarRoutine());
        }
    }

    IEnumerator RoarRoutine()
    {
        isRoaring = true;
        Debug.Log("Roar! (주변만 밝아짐)");

        // 1. 즉시 밝아짐
        if (flashLight != null)
        {
            flashLight.intensity = targetIntensity;
        }

        // 2. 적들을 경계 태세로 전환
        AlertAllEnemies();

        // 3. 지속 시간만큼 대기
        yield return new WaitForSeconds(roarDuration);

        // 4. 서서히 어두워짐 (페이드 아웃)
        float fadeTime = 0.5f;
        float timer = 0f;

        // 현재 밝기를 저장해두고 거기서부터 줄임
        float startIntensity = flashLight.intensity;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            // Lerp로 부드럽게 0으로
            flashLight.intensity = Mathf.Lerp(startIntensity, 0f, timer / fadeTime);
            yield return null;
        }

        // 확실하게 끄기
        flashLight.intensity = 0f;
        isRoaring = false;
    }

    void AlertAllEnemies()
    {
        // 추후 적 AI 구현 시 여기에 작성
        // 예: FindObjectsOfType<Enemy>().SetAlert(transform.position);
    }
}