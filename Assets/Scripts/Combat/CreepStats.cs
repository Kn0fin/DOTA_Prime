using UnityEngine;

public class CreepStats : MonoBehaviour
{
    private CreepConfig _config;
    private float _scalingFactor = 1f;

    public float MaxHealth { get; private set; }

    public float Armor { get; private set; }

    public float Damage { get; private set; }

    public float AttackSpeed { get; private set; }

    public float AttackRange { get; private set; }

    public float MoveSpeed { get; private set; }

    public float AggroRange { get; private set; }

    public float LeashDistance { get; private set; }

    public int GoldBounty { get; private set; }

    public int XpBounty { get; private set; }

    public CreepType CreepType { get; private set; }

    public CreepConfig Config => _config;

    public void Initialize(CreepConfig config, int gameTimeMinutes)
    {
        _config = config;
        _scalingFactor = config.GetScalingFactor(gameTimeMinutes);

        RecalculateStats();
    }
    
    public void UpdateScaling(int gameTimeMinutes)
    {
        if (_config == null) return;
        _scalingFactor = _config.GetScalingFactor(gameTimeMinutes);
        RecalculateStats();
    }
    
    private void RecalculateStats()
    {
        if (_config == null) return;

        MaxHealth = _config.MaxHealth * _scalingFactor;
        Armor = _config.Armor * _scalingFactor;
        Damage = _config.Damage * _scalingFactor;
        AttackSpeed = _config.AttackSpeed;
        AttackRange = _config.AttackRange;
        MoveSpeed = _config.MoveSpeed;
        AggroRange = _config.AggroRange;
        LeashDistance = _config.LeashDistance;
        GoldBounty = Mathf.RoundToInt(_config.GoldBounty * _scalingFactor);
        XpBounty = Mathf.RoundToInt(_config.XpBounty * _scalingFactor);
        CreepType = _config.CreepType;
    }
    
    public float CalculateDamageAfterArmor(float incomingDamage)
    {
        if (Armor <= 0f)
            return incomingDamage;

        float reduction = Armor * 0.06f / (1f + Armor * 0.06f);
        return incomingDamage * (1f - reduction);
    }
    
}