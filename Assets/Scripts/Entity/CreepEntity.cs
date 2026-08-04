using UnityEngine;

[RequireComponent(typeof(CreepStats))]
[RequireComponent(typeof(CreepHealth))]
[RequireComponent(typeof(CreepAttacker))]
[RequireComponent(typeof(AggroDetector))]
[RequireComponent(typeof(CreepStateMachine))]
[RequireComponent(typeof(LineCreepNavigationController))]
public class CreepEntity : MonoBehaviour, ISpawnable
{
    private CreepStats _stats;
    private CreepHealth _health;
    private CreepAttacker _attacker;
    private AggroDetector _aggroDetector;
    private CreepStateMachine _stateMachine;
    private LineCreepNavigationController _navigation;
    private WaypointNavigation _waypointNav;
    private JunglePatrol _junglePatrol;

    private Team _team;
    private Vector3 _spawnPosition;
    private CreepConfig _config;
    private bool _isJungleCreep;

    public GameObject GameObject => gameObject;
    
    public Team Team => _team;

    private void Awake()
    {
        CacheComponents();
    }

    private void CacheComponents()
    {
        _stats = GetComponent<CreepStats>();
        _health = GetComponent<CreepHealth>();
        _attacker = GetComponent<CreepAttacker>();
        _aggroDetector = GetComponent<AggroDetector>();
        _stateMachine = GetComponent<CreepStateMachine>();
        _navigation = GetComponent<LineCreepNavigationController>();
        _waypointNav = GetComponent<WaypointNavigation>();
        _junglePatrol = GetComponent<JunglePatrol>();
    }
    
    public void OnSpawn(Vector3 position, Quaternion rotation, Team team)
    {
        _team = team;
        _spawnPosition = position;
        
        transform.position = position;
        transform.rotation = rotation;

        if (_stats == null)
            CacheComponents();
        
        _isJungleCreep = _junglePatrol != null && _waypointNav == null;
        
        _health.Initialize(_stats, _team);
        _attacker.Initialize(_stats, _team);
        _aggroDetector.Initialize(_team, _stats.AggroRange);
        
        _health.OnDied -= HandleDeath;
        _health.OnDied += HandleDeath;
        
        CreepStateContext context = new CreepStateContext
        {
            GameObject = gameObject,
            Transform = transform,
            Health = _health,
            Attacker = _attacker,
            Navigation = _navigation,
            WaypointNav = _waypointNav,
            AggroDetector = _aggroDetector,
            CreepAttacker = _attacker,
            Team = _team,
            HomePosition = _spawnPosition,
            LeashDistance = _stats.LeashDistance,
            IsJungleCreep = _isJungleCreep
        };
        
        ICreepState initialState = _isJungleCreep
            ? (ICreepState)new IdleState()
            : (ICreepState)new MovingState();

        _stateMachine.Initialize(context, initialState);
    }
    
    public void OnDespawn()
    {
        _health.OnDied -= HandleDeath;
        _stateMachine.Reset();
        _attacker.ResetAttack();
        _aggroDetector.ClearTarget();
        
        if (_stats != null && _stats.Config != null)
        {
            CreepPool.Instance.Return(_stats.Config.Prefab, gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }


    private void HandleDeath(IAttacker killer)
    {
        // Стейт-машина сама перейдёт в DeadState через проверку IsAlive
        // Дополнительная логика (награда, эффекты) может быть здесь
    }
}
