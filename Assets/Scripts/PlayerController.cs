using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("1. Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 15f;
    public float wallJumpForce = 15f;
    public float climbSpeed = 5f;
    public float defaultGravity = 4f;

    // [추가] 레이캐스트 높이 조절용 (플레이어 크기에 맞춰 조절하세요)
    [Header("4. Raycast Settings")]
    public float raycastYOffset = 0.4f; // 중심에서 머리/발까지의 거리

    [Header("2. Grip System (Stamina)")]
    public float maxGrip = 100f;
    public float gripDrainRate = 20f;
    public float gripRecoveryRate = 50f;
    public Slider gripSlider;

    [Header("3. Detection")]
    public LayerMask groundLayer;
    public float detectionDistance = 0.6f;

    private Rigidbody2D rb;
    private float currentGrip;
    private bool isGrounded;
    private bool isClinging;
    private bool canCling = true;

    private bool onWallLeft;
    private bool onWallRight;
    private bool onCeiling;

    private float horizontalInput;
    private float verticalInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentGrip = maxGrip;
        rb.gravityScale = defaultGravity;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (horizontalInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (horizontalInput < 0) transform.localScale = new Vector3(-1, 1, 1);

        CheckSurroundings();
        HandleGrip();
        HandleJump();
    }

    private void FixedUpdate()
    {
        Move();
    }

    // --- [핵심 수정] 레이캐스트를 정교하게 개선 ---

    private void CheckSurroundings()
    {
        // 1. 바닥 감지 (기존과 동일)
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, detectionDistance + 0.1f, groundLayer);

        // 2. 벽 감지 (머리쪽과 발쪽 두 군데서 쏨!)
        Vector2 origin = transform.position;
        Vector2 upperOffset = new Vector2(0, raycastYOffset); // 머리 쪽 위치
        Vector2 lowerOffset = new Vector2(0, -raycastYOffset); // 발 쪽 위치

        // 왼쪽 벽 (위/아래 중 하나라도 닿으면 OK)
        bool wallLeftUpper = Physics2D.Raycast(origin + upperOffset, Vector2.left, detectionDistance, groundLayer);
        bool wallLeftLower = Physics2D.Raycast(origin + lowerOffset, Vector2.left, detectionDistance, groundLayer);
        onWallLeft = wallLeftUpper || wallLeftLower;

        // 오른쪽 벽 (위/아래 중 하나라도 닿으면 OK)
        bool wallRightUpper = Physics2D.Raycast(origin + upperOffset, Vector2.right, detectionDistance, groundLayer);
        bool wallRightLower = Physics2D.Raycast(origin + lowerOffset, Vector2.right, detectionDistance, groundLayer);
        onWallRight = wallRightUpper || wallRightLower;

        // 3. 천장 감지 (기존과 동일하게 중앙에서)
        onCeiling = Physics2D.Raycast(transform.position, Vector2.up, detectionDistance, groundLayer);

        // --- 매달리기 상태 결정 로직 ---
        bool touchingAnyWall = onWallLeft || onWallRight || onCeiling;

        if (!isGrounded && touchingAnyWall && canCling)
        {
            if (!isClinging) StartClinging();
        }
        else if (isGrounded)
        {
            // 바닥에 닿으면 매달리기 해제
            if (isClinging) StopClinging();
            canCling = true;
        }
        else if (!touchingAnyWall)
        {
            // 공중에 떴을 때 매달리기 해제
            if (isClinging) StopClinging();
        }
    }

    // ... (나머지 함수들은 기존과 동일합니다) ...
    private void HandleGrip() { /* 기존 코드 유지 */ if (isClinging) { currentGrip -= gripDrainRate * Time.deltaTime; if (currentGrip <= 0) { currentGrip = 0; ForceFall(); } } else if (isGrounded) { currentGrip += gripRecoveryRate * Time.deltaTime; currentGrip = Mathf.Clamp(currentGrip, 0, maxGrip); } if (gripSlider != null) gripSlider.value = currentGrip / maxGrip; }
    private void Move() { /* 기존 코드 유지 */ if (isClinging) { rb.gravityScale = 0; if (onCeiling) { rb.linearVelocity = new Vector2(horizontalInput * climbSpeed, 0); } else if (onWallLeft || onWallRight) { rb.linearVelocity = new Vector2(0, verticalInput * climbSpeed); } } else { rb.gravityScale = defaultGravity; rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y); } }
    private void HandleJump() { /* 기존 코드 유지 */ if (Input.GetButtonDown("Jump")) { if (isGrounded) { rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); } else if (isClinging) { StopClinging(); StartCoroutine(TemporarilyDisableCling()); if (onWallLeft) { rb.linearVelocity = new Vector2(wallJumpForce, jumpForce); } else if (onWallRight) { rb.linearVelocity = new Vector2(-wallJumpForce, jumpForce); } else if (onCeiling) { rb.linearVelocity = new Vector2(rb.linearVelocity.x, -5f); } } } }
    IEnumerator TemporarilyDisableCling() { /* 기존 코드 유지 */ canCling = false; yield return new WaitForSeconds(0.3f); canCling = true; }
    private void StartClinging() { /* 기존 코드 유지 */ isClinging = true; rb.gravityScale = 0; rb.linearVelocity = Vector2.zero; }
    private void StopClinging() { /* 기존 코드 유지 */ isClinging = false; rb.gravityScale = defaultGravity; }
    private void ForceFall() { /* 기존 코드 유지 */ Debug.Log("악력 소진!"); StopClinging(); StartCoroutine(TemporarilyDisableCling()); }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Collision2D에서는 .gameObject를 붙여야 태그를 확인할 수 있습니다.
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EatEnemy(collision.gameObject);
        }
    }
    private void EatEnemy(GameObject enemyObj) { /* 기존 코드 유지 */ Enemy enemyScript = enemyObj.GetComponent<Enemy>(); if (enemyScript != null) enemyScript.Die(); else Destroy(enemyObj); }

    // [팁] 레이캐스트가 어떻게 나가는지 눈으로 확인하는 기능
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector2 origin = transform.position;
        Vector2 upper = origin + new Vector2(0, raycastYOffset);
        Vector2 lower = origin + new Vector2(0, -raycastYOffset);

        Gizmos.DrawRay(origin, Vector2.down * (detectionDistance + 0.1f)); // 바닥
        Gizmos.DrawRay(origin, Vector2.up * detectionDistance); // 천장

        // 왼쪽 벽 (위/아래)
        Gizmos.DrawRay(upper, Vector2.left * detectionDistance);
        Gizmos.DrawRay(lower, Vector2.left * detectionDistance);

        // 오른쪽 벽 (위/아래)
        Gizmos.DrawRay(upper, Vector2.right * detectionDistance);
        Gizmos.DrawRay(lower, Vector2.right * detectionDistance);
    }

    
}