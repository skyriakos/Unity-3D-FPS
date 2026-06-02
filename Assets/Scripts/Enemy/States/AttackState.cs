using JetBrains.Annotations;
using UnityEngine;

public class AttackState : BaseState
{
    public float losePlayerTimer;
    public float moveTimer;

    private float shootTimer;

    public override void Enter()
    {
        
    }

    public override void Exit() 
    {
        
    }

    public override void Perform()
    {
        if (enemy.CanSeePlayer())
        {
            losePlayerTimer = 0;
            moveTimer += Time.deltaTime;
            shootTimer += Time.deltaTime;
            enemy.transform.LookAt(enemy.Player.transform);
            if (shootTimer > enemy.fireRate)
            {
                shoot();
            }


            if (moveTimer > Random.Range(3, 7))
            {
                enemy.Agent.SetDestination(enemy.transform.position + (Random.insideUnitSphere * 5));
                moveTimer = 0;
                //shootTimer += Time.deltaTime;
                //enemy.transform.LookAt(enemy.Player.transform);
            }
            enemy.LastKnownPos = enemy.Player.transform.position;
        }
        else
        {
            losePlayerTimer += Time.deltaTime;
            if (losePlayerTimer > 2)
            {
                stateMachine.ChangeState(new SearchState());
            }

        }
        
    }

        public void shoot()
        {
            Debug.Log("shoot");
            //shootTimer = 0;

            Transform gunBarrel = enemy.gunBarrel;
            GameObject bullet = GameObject.Instantiate(Resources.Load("Prefabs/Bullet") as GameObject, gunBarrel.position, enemy.transform.rotation);
            Vector3 shootDirection = (enemy.Player.transform.position - gunBarrel.transform.position).normalized;
            bullet.GetComponent<Rigidbody>().linearVelocity = Quaternion.AngleAxis(Random.Range(0f, 1f), Vector3.up) * shootDirection * 40;
            shootTimer = 0;
        }
}
