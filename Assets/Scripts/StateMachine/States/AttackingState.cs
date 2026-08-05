using UnityEngine;

public class AttackingState : ICreepState
{
    public string Name => "Attacking";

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
        
        if (context.IsJungleCreep)
        {
            float distanceFromHome = Vector3.Distance(
                context.Transform.position, context.HomePosition);

            if (distanceFromHome > context.LeashDistance)
            {
                context.StateMachine.TransitionTo(new ReturningState());
                return;
            }
        }
        
        if (context.AggroDetector == null || !context.AggroDetector.HasTarget)
        {
            OnTargetLost(context);
            return;
        }

        IDamageable target = context.AggroDetector.CurrentTarget;
        
        if (target == null || !target.IsAlive)
        {
            context.AggroDetector.ClearTarget();
            OnTargetLost(context);
            return;
        }
        
        if (target.Team == context.Team)
        {
            context.AggroDetector.ClearTarget();
            OnTargetLost(context);
            return;
        }
        
        float distanceToTarget = Vector3.Distance(
            context.Transform.position, target.Transform.position);

        if (distanceToTarget > context.Attacker.AttackRange)
        {
            if (context.Navigation != null)
            {
                context.Navigation.SetDestination(
                    target.Transform.position, "AttackTarget");
            }
        }
        else
        {
            if (context.Navigation != null)
            {
                context.Navigation.SetDestination(
                    context.Transform.position, "Attacking");
            }
            
            Vector3 lookDir = target.Transform.position - context.Transform.position;
            lookDir.y = 0;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                context.Transform.rotation = Quaternion.LookRotation(lookDir);
            }
            
            if (context.CreepAttacker != null)
            {
                context.CreepAttacker.TryAttack(target);
            }
        }
    }

    public void Exit(CreepStateContext context)
    {
    }

    private void OnTargetLost(CreepStateContext context)
    {
        if (context.IsJungleCreep)
        {
            context.StateMachine.TransitionTo(new ReturningState());
        }
        else
        {
            context.StateMachine.TransitionTo(new MovingState());
        }
    }
}
