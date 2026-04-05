
using UnityEngine;
using UnityEngine.UI;
public class HPManager : MonoBehaviour
{

    public enum HPType { Player, // 플레이어
        Enemy1, Enemy2, Enemy3, Enemy4, Enemy5, // 적
        Boss1, Boss2, Boss3 } // 보스

    [Header("타입")]
    public HPType hptype;

    [Header("체력 설정")]
    public Image HPBar;
    public float Health;
    public float MaxHealth;


    void Start()
    {


        HealthMaster(); // 체력 저장
        Health = MaxHealth;
    }


    void Update()
    {

    }

    public void HealthMaster()
    {

        switch (hptype)
        {
            case HPType.Player: MaxHealth = 100f; break; // Players

            case HPType.Enemy1: MaxHealth = 40f; break; // Enemeys

            case HPType.Enemy2: MaxHealth = 40f; break;

            case HPType.Enemy3: MaxHealth = 40f; break;

            case HPType.Enemy4: MaxHealth = 40f; break;

            case HPType.Enemy5: MaxHealth = 40f; break;

            case HPType.Boss1: MaxHealth = 300f; break; // Bossis

            case HPType.Boss2: MaxHealth = 400f; break;

            case HPType.Boss3: MaxHealth = 500f; break;


        }

    } // HealthMaster //
    public void DamageMaster(float Damage)
    {
        Health -= Damage;
        Debug.Log("체력 깎임" +  Health);

        HpbarFillAmount();

        if (Health <= 0)
        {
        /// 추후 여기에 KillCount 넣을겨 ///
            Die();
        }

    } // DamageMater //
    public void HpbarFillAmount()
    {
        if (HPBar != null)
        {
        HPBar.fillAmount = (float)Health / (float)MaxHealth;
        }
    }
    public void Die()
    {
        Destroy(gameObject);

        switch (hptype)
        {
        /// 추후 점수도 넣을겨 ///
        case HPType.Player:  break; // Players

        case HPType.Enemy1:  break; // Enmeys

        case HPType.Enemy2:  break;

        case HPType.Enemy3:  break;

        case HPType.Enemy4:  break;

        case HPType.Enemy5:  break;

        case HPType.Boss1:  break; // Bossis

        case HPType.Boss2:  break;

        case HPType.Boss3:  break;

        }
        
    }

}// Class //
