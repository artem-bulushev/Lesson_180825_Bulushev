using System;
using System.ComponentModel;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

namespace Code
{
    public class Ball : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private float _speed;
        [SerializeField] private Vector3 _spawnPoint;
        [SerializeField] private Brick brick;
        [SerializeField] private float _damage = 1.0f;
        [SerializeField] private AudioClip _clip;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private AudioMixerGroup _audioMixerGroup;
        [SerializeField] private AudioMixerGroup _audioMixerGroup2;

        private Vector2 _direction;

        private void Start()
        {
            Reset();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) && _direction == Vector2.zero)
            {
                Launch();
            }
        }

        public void Reset()
        {
            transform.position = _spawnPoint;
            SetVelocity(Vector2.zero);
        }

        private void SetVelocity(Vector2 direction)
        {
            _direction = direction;
            _rigidbody.velocity = _direction * _speed;
        }

        private void Launch()
        {
            int x = Random.Range(-1, 1);
            SetVelocity(new Vector2(x, 1).normalized);
        }

        private void OnCollisionEnter(Collision other)
        {
            if (other.transform.TryGetComponent(out Paddle paddle))
            {
                float deltaX = transform.position.x - other.transform.position.x;
                float ratio = deltaX / other.collider.bounds.size.x;
                SetVelocity(new Vector2(ratio, 1).normalized);
            }

            //if (other.collider.TryGetComponent(out Brick health))
            //{

            //    if (health.CanTakeDamage(_damage))
            //    {
            //        float alpha;
            //        alpha = 1f;
            //        alpha = alpha -= 0.2f;
            //    }
            //}
            else if (other.transform.TryGetComponent(out Brick brick))
            {
                //GameObject.GetComponent<Brick>().CanTakeDamage();
                brick.CanTakeDamage(_damage);

                //Destroy(brick.gameObject);
            }
            else if (other.transform.TryGetComponent(out DeadZone _))
            {
                Reset();
            }

            _audioSource.PlayOneShot(_clip);
        }
    }
}