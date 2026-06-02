using UnityEngine;

public class PatrolState : BaseState
{
    public int waypointNo; //way point number

    public float waitTimer;

    public override void Enter()
    {
        
    }

    public override void Perform()
    {
        PatrolCycle();

        if (enemy.CanSeePlayer())
        {
            stateMachine.ChangeState(new AttackState());
        }
    }

    public override void Exit()
    {
       
    }

    public void PatrolCycle()
    {
        if (enemy.Agent.remainingDistance < 0.2f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer > 3f)
            {

                if (waypointNo < enemy.path.waypoints.Count - 1)
                {
                    waypointNo++;
                }

                else
                {
                    waypointNo = 0;
                }

                enemy.Agent.SetDestination(enemy.path.waypoints[waypointNo].position);
                waitTimer = 0f;
            }
        }
    }
}
