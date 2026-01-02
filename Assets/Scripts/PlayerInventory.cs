using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    // 카드키 종류 정의 (열거형)
    public enum KeyColor { Red, Blue, Green, Yellow, Pink }

    [Header("UI Icons (Drag Images Here)")]
    public Image iconRed;
    public Image iconBlue;
    public Image iconGreen;
    public Image iconYellow;
    public Image iconPink;

    // 현재 보유 현황 (다른 스크립트에서 확인용)
    public bool hasRed = false;
    public bool hasBlue = false;
    public bool hasGreen = false;
    public bool hasYellow = false;
    public bool hasPink = false;

    // 외부(아이템)에서 호출할 함수
    public void GetKeyCard(KeyColor color)
    {
        switch (color)
        {
            case KeyColor.Red:
                hasRed = true;
                ActivateIcon(iconRed);
                Debug.Log("빨간색 카드키 획득!");
                break;
            case KeyColor.Blue:
                hasBlue = true;
                ActivateIcon(iconBlue);
                Debug.Log("파란색 카드키 획득!");
                break;
            case KeyColor.Green:
                hasGreen = true;
                ActivateIcon(iconGreen);
                Debug.Log("초록색 카드키 획득!");
                break;
            case KeyColor.Yellow:
                hasYellow = true;
                ActivateIcon(iconYellow);
                Debug.Log("노란색 카드키 획득!");
                break;
            case KeyColor.Pink:
                hasPink = true;
                ActivateIcon(iconPink);
                Debug.Log("핑크색 카드키 획득!");
                break;
        }
    }

    // UI 아이콘을 밝게 켜주는 함수
    void ActivateIcon(Image icon)
    {
        if (icon != null)
        {
            Color c = icon.color;
            c.a = 1f; // 투명도 100% (선명하게)
            icon.color = c;
        }
    }
}