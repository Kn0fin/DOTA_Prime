using UnityEngine;
public class CreepStateContext
{
    public GameObject GameObject { get; set; }
    
    public Transform Transform { get; set; }
    
    public IDamageable Health { get; set; }
    
    public IAttacker Attacker { get; set; }
    
    public LineCreepNavigationController Navigation { get; set; }
    
    public WaypointNavigation WaypointNav { get; set; }
    
    public AggroDetector AggroDetector { get; set; }

    public CreepAttacker CreepAttacker { get; set; }
    
    public CreepStateMachine StateMachine { get; set; }
    
    public Team Team { get; set; }
    
    public Vector3 HomePosition { get; set; }
    
    public float LeashDistance { get; set; }
    
    public bool IsJungleCreep { get; set; }
}
