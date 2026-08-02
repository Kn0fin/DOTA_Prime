using UnityEngine;

public class MovingState : ICreepState
{
    public string Name => "Moving";

    public void Enter(CreepStateContext context)
    {
    }

    public void Update(CreepStateContext context)
    {
        if (!context.Health.IsAlive)
        {
            context.StateMachine.TransitionTo(new DeadState());
            return;
        }

        if (context.AggroDetector != null && context.AggroDetector.HasTarget)
        {
            context.StateMachine.TransitionTo(new AttackingState());
            return;
        }

        if (context.IsJungleCreep && context.Navigation != null && context.Navigation._bIsReachedDestination)
        {
            context.StateMachine.TransitionTo(new IdleState());
            return;
        }
    }

    public void Exit(CreepStateContext context)
    {
    }
}
