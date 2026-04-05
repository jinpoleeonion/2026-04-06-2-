using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    [Header("플레이어 스텟")]
    public float Speed;
    public float Spin;

    float isTop = 4.3f;
    float isBottom = -4.3f;
    float isLeft = -8.3f;
    float isRight = 8.3f;


    void Start()
    {
        
    }

    void Update()
    {
        // 다리
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        transform.Rotate(0, 0, h * -Spin * Time.deltaTime);

        // 단 문워크는 하지마
        if (v < 0)
            v = 0;


        Vector3 move = new Vector3(0, v, 0);
        transform.Translate(move * Speed * Time.deltaTime);


        // 맵 탈출 방지턱
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, isLeft, isRight);
        pos.y = Mathf.Clamp(pos.y, isBottom, isTop);

        transform.position = pos;

    }

     void OnTriggerEnter2D(Collider2D collision)
    {
        HPManager hpscript = GetComponent<HPManager>();
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (hpscript != null)
            {
                hpscript.Health -= 30f;
                Debug.Log("적과 충돌!" + hpscript.Health);
            }
        }
    }

}// Class //
