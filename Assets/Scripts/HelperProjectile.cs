using UnityEngine;

public class HelperProjectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 10f; // 날아가는 속도
    public GameObject explosionEffect; // (선택) 쾅 터지는 이펙트

    private Transform target; // 목표물(잼머)

    void Start()
    {
        // 태어날 때 가장 가까운 잼머를 찾는다
        FindClosestJammer();

        // 만약 잼머가 하나도 없으면? 2초 뒤에 그냥 사라짐 (허공에 쏘는 것 방지)
        if (target == null)
        {
            Destroy(gameObject, 2.0f);
        }
    }

    void Update()
    {
        if (target != null)
        {
            // 타겟(잼머) 쪽으로 이동 (벽 뚫음)
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

            // 타겟을 바라보게 회전 (선택사항)
            Vector3 dir = target.position - transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        else
        {
            // 날아가던 도중에 잼머가 이미 사라졌다면? -> 자폭
            Destroy(gameObject);
        }
    }

    // 가장 가까운 잼머 찾는 함수
    void FindClosestJammer()
    {
        GameObject[] jammers = GameObject.FindGameObjectsWithTag("Jammer");
        float closestDistance = Mathf.Infinity;
        GameObject closestJammer = null;

        foreach (GameObject jammer in jammers)
        {
            float distance = Vector3.Distance(transform.position, jammer.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestJammer = jammer;
            }
        }

        if (closestJammer != null)
        {
            target = closestJammer.transform;
        }
    }

    // 잼머랑 부딪히면 쾅!
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jammer"))
        {
            // 1. 잼머 파괴
            Destroy(collision.gameObject);

            // 2. 폭발 이펙트 생성 (있으면)
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }

            // 3. 나 자신(조력자)도 소멸
            Destroy(gameObject);
        }
    }
}