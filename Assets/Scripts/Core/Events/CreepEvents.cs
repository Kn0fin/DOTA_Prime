using System;
using UnityEngine;

public static class CreepEvents
{
    public static event Action<IDamageable, IAttacker> OnCreepDied;

    public static event Action<Team, Lane, int> OnWaveSpawned;
    
    public static event Action<CampType, Vector3> OnCampSpawned;
    
    public static event Action<GameObject, string> OnStateChanged;
    
    public static void RaiseWaveSpawned(Team team, Lane lane, int waveNumber)
    {
        OnWaveSpawned?.Invoke(team, lane, waveNumber);
    }
    
    public static void RaiseCreepDied(IDamageable victim, IAttacker killer)
    {
        OnCreepDied?.Invoke(victim, killer);
    }
    
    public static void RaiseCampSpawned(CampType campType, Vector3 position)
    {
        OnCampSpawned?.Invoke(campType, position);
    }
    
    public static void RaiseStateChanged(GameObject creep, string newState)
    {
        OnStateChanged?.Invoke(creep, newState);
    }
}
