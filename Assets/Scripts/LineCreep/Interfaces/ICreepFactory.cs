using UnityEngine;

public interface ICreepFactory
{
    CreepBase Create(Transform parent);
}