using UnityEngine;

public class SearchState : BaseState
{
    private float searchTimer;
    private float moveTimer;

    public override void Enter()
    {
       enemy.Agent.SetDestination(enemy.LastKnownPos); 
       searchTimer = 0;
    }

    public override void Exit() { }

    public override void Perform()
    {
        if (enemy.CanSeePlayer())
        {
            stateMachine.ChangeState(new AttackState());
        }

        if (enemy.Agent.remainingDistance < enemy.Agent.stoppingDistance) 
        {
            searchTimer += Time.deltaTime;
            moveTimer += Time.deltaTime;

            if (moveTimer > Random.Range(3, 7))
            {
                enemy.Agent.SetDestination(enemy.transform.position + (Random.insideUnitSphere * 5));
                moveTimer = 0;
                //shootTimer += Time.deltaTime;
                //enemy.transform.LookAt(enemy.Player.transform);
            }


            if (searchTimer > 10) 
            {
                stateMachine.ChangeState(new PatrolState());
            }  
        }
    }
}
