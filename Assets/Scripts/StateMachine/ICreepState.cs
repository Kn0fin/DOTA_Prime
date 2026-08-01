public interface ICreepState
{
    void Enter(CreepStateContext context);
    
    void Update(CreepStateContext context);
    
    void Exit(CreepStateContext context);
    
    string Name { get; }
}

