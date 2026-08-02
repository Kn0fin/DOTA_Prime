using UnityEngine;

public class DeadState : ICreepState
{
    public string Name => "Dead";
    public void Enter(CreepStateContext context)
    {
        if (context.GameObject != null)
        {
            var spawnable = context.GameObject.GetComponent<ISpawnable>();
            if (spawnable != null)
            {
                spawnable.OnDespawn();
            }
        }
    }
    
    public void Update(CreepStateContext context)
    {
    }
    
    public void Exit(CreepStateContext context)
    {
    }
}
