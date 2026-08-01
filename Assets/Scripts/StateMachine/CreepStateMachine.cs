using UnityEngine;

public class CreepStateMachine : MonoBehaviour
{
    private ICreepState _currentState;
    private CreepStateContext _context;
    
    public ICreepState CurrentState => _currentState;
    
    public string CurrentStateName => _currentState?.Name ?? "None";
    
    public void Initialize(CreepStateContext context, ICreepState initialState)
    {
        _context = context;
        _context.StateMachine = this;
        TransitionTo(initialState);
    }
    
    
    public void TransitionTo(ICreepState newState)
    {
        if (newState == null) return;

        _currentState?.Exit(_context);
        _currentState = newState;
        _currentState.Enter(_context);

        CreepEvents.RaiseStateChanged(gameObject, _currentState.Name);
    }
    

    private void Update()
    {
        _currentState?.Update(_context);
    }
    
    
    public void Reset()
    {
        _currentState?.Exit(_context);
        _currentState = null;
    }
}
