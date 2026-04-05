using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public enum EnemyType { Enemy1, Enemy2, Enemy3, Enemy4, Enemy5 }
    public EnemyType enemytype;


    [Header("적 설정 / 총알")]
    public GameObject BulletPrefab;
    public float Speed;
    public float Spin;

    [Header("쫒아갈 대상")]
    public GameObject target;

    [Header("총알 스폰위치")]
    public Transform FirePoint;

    [Header("총알발사 딜레이")]
    public float FireRate = 2f;
    float NextFireTime;
    float FireDelay;



    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (target == null) return;

        switch (enemytype)
        {

            case EnemyType.Enemy1:

                FireDelay += Time.deltaTime;

                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * Speed * Time.deltaTime);

                if (FireDelay > NextFireTime) // 2초 딜레이 발사
                {
                    ShootEnemy1();
                    NextFireTime = FireDelay + FireRate; // 딜레이값에 2초를 추가하여 딜레이 반복

                }
                break;

            case EnemyType.Enemy2:

                FireDelay += Time.deltaTime;

                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * Speed * Time.deltaTime);

                if (FireDelay > NextFireTime) // 2초 딜레이 발사
                {
                    ShootEnemy2();
                    NextFireTime = FireDelay + FireRate; // 딜레이값에 2초를 추가하여 딜레이 반복

                }
                break;

            case EnemyType.Enemy3:

                FireDelay += Time.deltaTime;

                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * Speed * Time.deltaTime);

                if (FireDelay > NextFireTime) // 2초 딜레이 발사
                {
                    ShootEnemy3();
                    NextFireTime = FireDelay + FireRate; // 딜레이값에 2초를 추가하여 딜레이 반복

                }
                break;

            case EnemyType.Enemy4:

                FireDelay += Time.deltaTime;

                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * Speed * Time.deltaTime);

                if (FireDelay > NextFireTime) // 2초 딜레이 발사
                {
                    ShootEnemy4();
                    NextFireTime = FireDelay + FireRate; // 딜레이값에 2초를 추가하여 딜레이 반복

                }
                break;

            case EnemyType.Enemy5:

                FireDelay += Time.deltaTime;

                transform.right = target.transform.position - transform.position;
                transform.Translate(Vector3.right * Speed * Time.deltaTime);

                if (FireDelay > NextFireTime) // 2초 딜레이 발사
                {
                    ShootEnemy5();
                    NextFireTime = FireDelay + FireRate; // 딜레이값에 2초를 추가하여 딜레이 반복

                }
                break;
        }

    }


    void ShootEnemy1()
    {
        if (BulletPrefab != null && FirePoint != null)
        {
            GameObject bullet = Instantiate(BulletPrefab, transform.position, FirePoint.rotation);
            Bullet Script = bullet.GetComponent<Bullet>();
            if (Script != null)
            {
                Script.isHoming = true;
            }
        }
    }

    void ShootEnemy2()
    {
        StartCoroutine(Enemy2Magic());
    }
    IEnumerator Enemy2Magic()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject bullet = Instantiate(BulletPrefab, transform.position, FirePoint.rotation);
            Bullet Script = bullet.GetComponent<Bullet>();
            if (Script != null)
            {

            Script.isHoming = true;
            Script.Speed = 3f;
            Script.RotationSpin = 150f;

            }

            yield return new WaitForSeconds(0.5f);
        }
    }
    void ShootEnemy3()
    {
        float spacing = 0.8f;

        for (int i = -2; i <= 2; i++)
        {
            Vector3 VerticalOffset = transform.up * (i * spacing);
            Vector3 SpawnPosition = FirePoint.position + VerticalOffset;

            GameObject bullet = Instantiate(BulletPrefab, transform.position, FirePoint.rotation);
            Bullet Script = bullet.GetComponent<Bullet>();

            if (Script != null)
            {
                Script.isHoming = true;
                Script.Speed = 2.0f;
                Script.RotationSpin = 15f;
            }

        }

    }
    void ShootEnemy4()
    {
        if (FirePoint == null || BulletPrefab == null) return;

        GameObject bullet = Instantiate(BulletPrefab, transform.position, FirePoint.rotation);
        Vector2 DirToPlayer = (target.transform.position - FirePoint.position).normalized;

        Bullet Script = bullet.GetComponent<Bullet>();

        if (Script != null)
        {
            Script.isHoming = true;
        }
    }
    void ShootEnemy5()
    {
        GameObject bullet = Instantiate(BulletPrefab, transform.position, FirePoint.rotation);
        Bullet Script = bullet.GetComponent<Bullet>();

        if (Script != null)
        {
            Script.isHoming = true;
        }
    }

} // Class //
