using UnityEngine;

public class HelperItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 플레이어의 시스템 스크립트를 가져옴
            PlayerHelperSystem playerSystem = collision.GetComponent<PlayerHelperSystem>();

            if (playerSystem != null)
            {
                // 조력자 추가 함수 호출
                playerSystem.AddHelper();

                // 아이템은 사라짐
                Destroy(gameObject);
            }
        }
    }
}