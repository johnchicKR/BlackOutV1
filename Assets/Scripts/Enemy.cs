using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Sprite Settings")]
    public SpriteRenderer aliveSprite; // 살아있는 모습
    public SpriteRenderer deadSprite;  // 죽은 모습 (Dead 자식 오브젝트)

    [Header("Effect Settings")]
    public ParticleSystem waveEffect;  // 파동 이펙트

    [Header("Drop Item Settings")]
    public GameObject[] keyCardPrefabs; // 여러 종류의 키카드를 넣을 수 있는 배열

    [Range(0, 100)]
    public float dropChance = 100f; // 드랍 확률 (0~100%)

    [Header("Sound Settings")]
    public AudioClip deathSound;
    [Range(0f, 3f)] // [변경] 볼륨 조절 범위를 좀 더 늘렸습니다 (0~3배)
    public float soundVolume = 1.0f;

    // 시작 시 컴포넌트 자동 연결 및 초기화
    private void Start()
    {
        if (aliveSprite == null) aliveSprite = GetComponent<SpriteRenderer>();
        if (deadSprite == null)
        {
            Transform deadChild = transform.Find("Dead");
            if (deadChild != null) deadSprite = deadChild.GetComponent<SpriteRenderer>();
        }

        // 초기 상태: 산 건 켜고, 죽은 건 끄기
        if (aliveSprite != null) aliveSprite.enabled = true;
        if (deadSprite != null) deadSprite.enabled = false;
    }

    // 외부에서 호출되는 죽음 함수
    public void Die()
    {
        // 이미 죽은 상태면 로직 실행 안 함 (중복 방지)
        if (GetComponent<Collider2D>().enabled == false) return;

        EnemyPatrol patrol = GetComponent<EnemyPatrol>();
        if (patrol != null)
        {
            patrol.enabled = false; // 이제 더 이상 움직이지 않습니다!
        }

        // 1. 충돌체 끄기
        GetComponent<Collider2D>().enabled = false;

        // 2. 물리 멈추기 (시체 고정)
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        // 3. 스프라이트 교체
        if (aliveSprite != null) aliveSprite.enabled = false;
        if (deadSprite != null) deadSprite.enabled = true;

        // 4. 파동 끄기
        if (waveEffect != null)
        {
            waveEffect.Stop();
            waveEffect.Clear();
        }

        // ▼▼▼ [수정됨] 사운드 재생 방식 변경 (2D 사운드로 크게!) ▼▼▼
        PlayDeathSound2D();
        // ▲▲▲

        // 5. [핵심] 랜덤 아이템 드랍
        DropItem();

        // 6. 매니저에게 사망 보고
        if (GameManager.instance != null)
        {
            GameManager.instance.DecreaseEnemyCount();
        }

        Debug.Log("으악! (사망 + 사운드 2D 재생 + 랜덤 아이템 드랍)");
    }

    // 랜덤 아이템 생성 함수
    void DropItem()
    {
        // 등록된 아이템이 있고, 확률에 당첨되었는지 확인
        if (keyCardPrefabs != null && keyCardPrefabs.Length > 0)
        {
            if (Random.Range(0f, 100f) <= dropChance)
            {
                // 배열 중에서 랜덤한 번호(Index) 하나 뽑기
                int randomIndex = Random.Range(0, keyCardPrefabs.Length);

                // 해당 아이템 생성 (위치는 시체보다 살짝 위)
                Instantiate(keyCardPrefabs[randomIndex], transform.position + Vector3.up * 0.5f, Quaternion.identity);

                Debug.Log($"뽑힌 번호: {randomIndex}번 / 총 개수: {keyCardPrefabs.Length}");
            }
        }
    }

    // ▼▼▼ [추가됨] 소리를 거리 무시하고 빵빵하게 틀어주는 함수 ▼▼▼
    void PlayDeathSound2D()
    {
        if (deathSound == null) return;

        // 1. 임시 오디오 오브젝트 생성
        GameObject go = new GameObject("TempAudio_EnemyDeath");

        // 2. AudioSource 컴포넌트 추가
        AudioSource audio = go.AddComponent<AudioSource>();

        // 3. 설정 (여기가 핵심!)
        audio.clip = deathSound;
        audio.volume = soundVolume; // 설정한 볼륨 적용
        audio.spatialBlend = 0f;    // ★ 0 = 2D (거리 상관없이 내 귀 바로 옆에서 들림)
                                    // ★ 1 = 3D (멀어지면 작게 들림)

        // 4. 재생 및 자동 삭제
        audio.Play();
        Destroy(go, deathSound.length); // 소리 끝나면 오브젝트 삭제
    }
}