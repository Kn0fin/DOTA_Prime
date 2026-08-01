using UnityEngine;

public interface ISpawnable
{
    void OnSpawn(Vector3 position, Quaternion rotation, Team team);
    
    void OnDespawn();
    
    GameObject GameObject { get; }
}