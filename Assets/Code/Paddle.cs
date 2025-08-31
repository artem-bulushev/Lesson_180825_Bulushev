using System;
using UnityEngine;

namespace Code
{
    public class Paddle : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private float _speed;
        private float _axis;

        private void Update()
        {
            _axis = Input.GetAxis("Horizontal");
        }

        private void FixedUpdate()
        {
            Vector3 newPosition = _rigidbody.position + Vector3.right * _axis * _speed * Time.fixedDeltaTime;
            _rigidbody.MovePosition(newPosition);
        }
    }
}