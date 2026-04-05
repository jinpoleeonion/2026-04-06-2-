using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    float isTop = 10f;
    float isBottom = -10f;
    float isLeft = -6f;
    float isRight = 6f;



    public bool isPlayerAlive = true;



    void Start()
    {
        if (Instance == null)
        {

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else { Destroy(gameObject); }
    }


    void Update()
    {
        // 적 / 총알 삭제 벽
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, isLeft, isRight);
        pos.y = Mathf.Clamp(pos.y, isBottom, isTop);

        transform.position = pos;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 만약에 총알/적 태그를 가진 오브젝트가
        // 무엇의 pos인가
        // 만약에 그 무엇의 pos 값에 닿이면
        // Destroy
        if (collision.gameObject.CompareTag("EnemyBullet")||
            collision.gameObject.CompareTag("Enemy")||
            collision.gameObject.CompareTag("Boss")||
            collision.gameObject.CompareTag("BossBullet"))
        {
            Vector3 pos = collision.gameObject.transform.position;
            if (pos.x < isLeft || pos.x > isRight || pos.y < isBottom || pos.y > isTop)
            {
                Destroy(collision.gameObject);
            }

        }
    }
}
