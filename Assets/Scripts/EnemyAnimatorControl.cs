using UnityEngine;

public class EnemyAnimatorControl : MonoBehaviour
{
    EnemySoldier enemy;
    private void Awake()
    {
        enemy = GetComponentInParent<EnemySoldier>();

        Debug.Log(enemy == null ? "EnemySoldier NOT FOUND!" : "EnemySoldier FOUND!");
    }

    public void KillingPlayer() => enemy.KillPlayer(); 
}
