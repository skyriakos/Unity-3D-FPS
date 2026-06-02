using UnityEngine;

public abstract class BaseState
{

    public StateMachine stateMachine;

    public Enemy enemy;

    public abstract void Enter(); // arcikopoihsh metavlitwn

    public abstract void Perform(); // enemy walking; na tsekari an o player einai sto volis tou

    public abstract void Exit(); // alagi animation


}
