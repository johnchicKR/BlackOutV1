using UnityEngine;
using System.Collections.Generic;

public class StatusPanel : MonoBehaviour
{
    [Header("수동으로 연결할 불빛 오브젝트들")]
    // ▼▼▼ 에디터에서 미리 만들어둔 불빛(SpriteRenderer)들을 여기에 드래그해서 넣으세요! ▼▼▼
    public List<SpriteRenderer> enemyLights = new List<SpriteRenderer>();
    public List<SpriteRenderer> leverLights = new List<SpriteRenderer>();

    [Header("적 표시등 이미지 (기본: 빨강 → 완료: 꺼짐)")]
    public Sprite enemyRedSprite;   // 적이 남았을 때 (빨강 켜짐) - 준비한 '빨간불' 이미지
    public Sprite enemyOffSprite;   // 적을 잡았을 때 (꺼짐/검정) - 준비한 '꺼진' 이미지

    [Header("레버 표시등 이미지 (기본: 꺼짐 → 완료: 초록)")]
    public Sprite leverOffSprite;   // 레버 안 당겼을 때 (꺼짐/검정) - '꺼진' 이미지 재사용 가능
    public Sprite leverGreenSprite; // 레버 당겼을 때 (초록 켜짐) - 준비한 '초록불' 이미지

    // 1. 초기 세팅 (게임 시작 시 GameManager가 호출)
    // 이제 개수를 몰라도 됩니다. 님이 배치한 대로 초기 이미지만 세팅합니다.
    public void SetupPanel()
    {
        // 적 불빛 초기화: 모두 '빨강(남음)' 상태로 시작
        foreach (var light in enemyLights)
        {
            if (light != null) light.sprite = enemyRedSprite;
        }

        // 레버 불빛 초기화: 모두 '꺼짐(안 당김)' 상태로 시작
        foreach (var light in leverLights)
        {
            if (light != null) light.sprite = leverOffSprite;
        }
    }

    // 2. 상태 업데이트 (적 죽거나 레버 당길 때 호출)
    public void UpdateDisplay(int enemiesLeft, int leversActivated)
    {
        // [적 표시등 업데이트]
        // 배치된 불빛 개수와 실제 적 개수가 다를 수 있으므로, 리스트 개수를 기준으로 계산합니다.
        int enemiesDead = enemyLights.Count - enemiesLeft; // 죽은 놈 수

        for (int i = 0; i < enemyLights.Count; i++)
        {
            if (enemyLights[i] == null) continue;

            // 죽은 수만큼은 '꺼짐(Off)', 나머지는 '빨강(Red)'
            if (i < enemiesDead) enemyLights[i].sprite = enemyOffSprite;
            else enemyLights[i].sprite = enemyRedSprite;
        }

        // [레버 표시등 업데이트]
        for (int i = 0; i < leverLights.Count; i++)
        {
            if (leverLights[i] == null) continue;

            // 활성화된 수만큼 '초록(Green)', 나머지는 '꺼짐(Off)'
            if (i < leversActivated) leverLights[i].sprite = leverGreenSprite;
            else leverLights[i].sprite = leverOffSprite;
        }
    }
}