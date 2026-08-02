using UnityEngine;

public class IdleState : ICreepState
{
    public string Name => "Idle";

    public void Enter(CreepStateContext context)
    {
    }

    public void Update(CreepStateContext context)
    {
        if (context.Health.IsAlive)
        {
            context.StateMachine.TransitionTo(new DeadState());
            return;
        }

        if (context.AggroDetector != null && context.AggroDetector.HasTarget)
        {
            context.StateMachine.TransitionTo(new AttackingState());
            return;
        }

        if(context.WaypointNav != null)
        {
            context.StateMachine.TransitionTo(new MovingState());
            return;
        }
    }

    public void Exit(CreepStateContext context)
    {
    }
}