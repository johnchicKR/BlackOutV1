using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("설정")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2.0f;

    [Header("방향 설정")]
    public bool spriteFaceRight = true;

    private Transform currentTarget;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentTarget = pointB;
    }

    void FixedUpdate()
    {
        // 1. 높이(Y)는 무시하고, 좌우(X) 거리만 계산해서 방향 잡기
        // 포인트가 위에 있든 아래에 있든, 내 오른쪽이냐 왼쪽이냐만 따짐
        float direction = (currentTarget.position.x > transform.position.x) ? 1 : -1;

        // 2. [핵심] Y축 속도는 건드리지 않음! (rb.linearVelocity.y 유지)
        // 이렇게 해야 중력에 의해 바닥으로 계속 떨어지면서 이동함
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

        // 3. 방향 바라보기
        LookAtTarget();

        // 4. 도착 확인 (X축 거리만 체크)
        // 내 X좌표와 목표 X좌표의 차이가 0.5보다 작으면 도착한 것으로 침
        if (Mathf.Abs(transform.position.x - currentTarget.position.x) < 0.5f)
        {
            ChangeTarget();
        }
    }

    void ChangeTarget()
    {
        if (currentTarget == pointA) currentTarget = pointB;
        else currentTarget = pointA;
    }

    void LookAtTarget()
    {
        Vector3 scale = transform.localScale;

        // 타겟이 내 오른쪽에 있으면
        if (currentTarget.position.x > transform.position.x)
        {
            scale.x = spriteFaceRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        }
        // 타겟이 내 왼쪽에 있으면
        else
        {
            scale.x = spriteFaceRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
        }

        transform.localScale = scale;
    }
}