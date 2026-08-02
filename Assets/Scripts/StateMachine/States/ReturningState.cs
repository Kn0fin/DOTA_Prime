using UnityEngine;

public class ReturningState : ICreepState
{
    private const float ArrivalThreshold = 1.5f;

    public string Name => "Returning";

    public void Enter(CreepStateContext context)
    {
        if (context.Navigation != null)
        {
            context.Navigation.SetDestination(context.HomePosition, "Home");   
        }

        if (context.AggroDetector != null)
        {
            context.AggroDetector.SetEnabled(false);
        }
    }

    public void Update(CreepStateContext context)
    {
        if(!context.Health.IsAlive)
        {
            context.StateMachine.TransitionTo(new DeadState());
            return;
        }

        float distanceToHome = Vector3.Distance(
            context.Transform.position, context.HomePosition);

        if (distanceToHome < ArrivalThreshold)
        {
            context.StateMachine.TransitionTo(new IdleState());
            return;
        }
    }

    public void Exit(CreepStateContext context)
    {
        if (context.AggroDetector != null)
        {
            context.AggroDetector.SetEnabled(true);
        }
    }
}
