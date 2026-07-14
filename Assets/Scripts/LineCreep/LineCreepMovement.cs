using System;
using UnityEngine;

public class LineCreepMovement : MonoBehaviour
{
   private CharacterController _characterController;
   private Vector3 _velocity;
   private float _gravity = -9.81f;

   private void Awake()
   {
      _characterController = GetComponent<CharacterController>();
   }

   private void Update()
   {
      if (_characterController.isGrounded && _velocity.y < 0)
         _velocity.y = -2f;
      
      _velocity.y += _gravity * Time.deltaTime;
      _characterController.Move(_velocity * Time.deltaTime);
   }
}
