using System;
using UnityEngine;

public class LineCreepNavigationController : MonoBehaviour
{
  [SerializeField] private float speed;
  [SerializeField] private float _rotationSpeed;
  [SerializeField] private float _stopDistance;

  [SerializeField] private string _name;
  
  private Vector3 _destination;
  private CharacterController _characterController;

  public bool _bIsReachedDestination;

  private void Awake()
  {
    _destination = transform.position;
    _bIsReachedDestination = true;
    _characterController = GetComponent<CharacterController>(); 
  }

  private void Update()
  {
    if (transform.position != _destination)
    {
      Vector3 direction = _destination - transform.position;
      direction.y = 0;
      
      float  destionationDistance = direction.magnitude;

      if (destionationDistance >= _stopDistance)
      {
        _bIsReachedDestination = false;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(
          transform.rotation,
          targetRotation,
          _rotationSpeed * Time.deltaTime);
        
        Vector3 movement = direction.normalized * (speed * Time.deltaTime);
        movement.y = 0;
        _characterController.Move(movement);
      }
      else
      {
        _bIsReachedDestination = true;
      }
    }
  }

  public void SetDestination(Vector3 pointPosition, string pointName)
  {
    _destination = new  Vector3(pointPosition.x, transform.position.y, pointPosition.z);
    name = pointName;
    _bIsReachedDestination = false;
  }
}
