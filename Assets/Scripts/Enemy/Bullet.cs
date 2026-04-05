using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    //[Header("ÃÑ¾Ë Å¸°Ù")]
     GameObject target;


    [Header("ÃÑ¾Ë ¼³Á¤")]
    public float Speed = 3f;
    public float RotationSpin = 15f;
    public bool isHoming;


    [Header("½Ã°£")]
    float activeTimer = 0f;
    float HomingStopDelay = 5f;
    float EnemyColliderDelay = 0.2f;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        activeTimer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        Timer();
        HomingCheck();


        Move();

    }

    public void Timer()
    {
        activeTimer += Time.deltaTime;
    }

    void HomingCheck()
    {
        if (activeTimer >= HomingStopDelay)
        {
            isHoming = false;
        }
    }

    public void Move()
    {

        if (target == null || !GameManager.Instance.isPlayerAlive)
        {
            transform.Translate(Vector3.right * Speed * Time.deltaTime);
            return;
        }

        if (isHoming == true)
        {
            Vector2 Direction = target.transform.position - transform.position;

            transform.right = Vector3.Slerp(transform.right, Direction, RotationSpin * Time.deltaTime);
        }

        transform.Translate(Vector3.right * Speed * Time.deltaTime);

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        HPManager HPScript = collision.GetComponent<HPManager>();

        if (collision.gameObject.CompareTag("Enemy"))
        {

            if (HPScript != null)
            {
                float Damage = 0;

                if (activeTimer >= EnemyColliderDelay)
                {
                    Destroy(gameObject);

                    switch (HPScript.hptype)
                    {

                        case HPManager.HPType.Enemy1: Damage = 40f; break;

                        case HPManager.HPType.Enemy2: Damage = 40f; break;

                        case HPManager.HPType.Enemy3: Damage = 40f; break;

                        case HPManager.HPType.Enemy4: Damage = 40f; break;

                        case HPManager.HPType.Enemy5: Damage = 40f; break;
                    }

                    HPScript.DamageMaster(Damage);
                }
              
                }

            }

            if (collision.gameObject.CompareTag("Player"))
            {
            if (HPScript != null)
            {
                float Damage = 0;
                Destroy(gameObject);
                switch (HPScript.hptype){
                    case HPManager.HPType.Player: Damage = 20f; break;
                }
                HPScript.DamageMaster(Damage);
            }
            }

        }
}

