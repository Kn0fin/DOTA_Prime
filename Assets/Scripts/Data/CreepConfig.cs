using UnityEngine;

[CreateAssetMenu(fileName = "NewCreepConfig", menuName = "Creeps/CreepConfig")]
public class CreepConfig : ScriptableObject
{
    [Header("Identification")]
    [Tooltip("Отображаемое имя крипа")]
    [SerializeField] private string _displayName;

    [Tooltip("Тип крипа")]
    [SerializeField] private CreepType _creepType;

    [Tooltip("Префаб крипа")]
    [SerializeField] private GameObject _prefab;

    [Header("Health & Defense")]
    [Tooltip("Базовое максимальное здоровье")]
    [SerializeField] private float _maxHealth = 550f;

    [Tooltip("Базовая броня (снижает физический урон)")]
    [SerializeField] private float _armor = 2f;

    [Header("Attack")]
    [Tooltip("Базовый урон за атаку")]
    [SerializeField] private float _damage = 20f;

    [Tooltip("Скорость атаки (атак в секунду)")]
    [SerializeField] private float _attackSpeed = 1f;

    [Tooltip("Дальность атаки (юниты)")]
    [SerializeField] private float _attackRange = 1.5f;

    [Header("Movement")]
    [Tooltip("Скорость перемещения")]
    [SerializeField] private float _moveSpeed = 3.25f;

    [Header("Aggro")]
    [Tooltip("Радиус обнаружения врагов")]
    [SerializeField] private float _aggroRange = 5f;

    [Tooltip("Дистанция привязки (для лесных крипов: возврат в лагерь)")]
    [SerializeField] private float _leashDistance = 10f;

    [Header("Bounty")]
    [Tooltip("Золото за убийство")]
    [SerializeField] private int _goldBounty = 40;

    [Tooltip("Опыт за убийство")]
    [SerializeField] private int _xpBounty = 57;

    [Header("Scaling")]
    [Tooltip("Множитель увеличения статов каждые 5 минут (0.05 = 5%)")]
    [SerializeField] private float _scalingMultiplier = 0.05f;
    
    public string DisplayName => _displayName;
    public CreepType CreepType => _creepType;
    public GameObject Prefab => _prefab;
    public float MaxHealth => _maxHealth;
    public float Armor => _armor;
    public float Damage => _damage;
    public float AttackSpeed => _attackSpeed;
    public float AttackRange => _attackRange;
    public float MoveSpeed => _moveSpeed;
    public float AggroRange => _aggroRange;
    public float LeashDistance => _leashDistance;
    public int GoldBounty => _goldBounty;
    public int XpBounty => _xpBounty;
    public float ScalingMultiplier => _scalingMultiplier;
    
    public float GetScalingFactor(int gameTimeMinutes)
    {
        int intervals = gameTimeMinutes / 5;
        return 1f + (intervals * _scalingMultiplier);
    }
}