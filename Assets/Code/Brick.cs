using UnityEngine;
using System.Collections;

namespace Code
{
    public class Brick : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private float _health = 3.0f;
        [SerializeField] private Renderer _renderer;
        public Vector2 BrickSize => new Vector2(3.2f, 1.2f);
        private bool _isAlive = true;
        public void ChangeAlfa(float newAlfa)
        {
            Color color = _renderer.material.color;
            color.a = newAlfa;
            _renderer.material.color = color;
        }
        public void SetColor(Color color)
        {
            _meshRenderer.material.color = color;
        }
        public bool CanTakeDamage(float damage)
        {
            if (_isAlive == false)
            {
                return false;
            }

            _health -= damage;

            if (_health <= 0)
            {
                //Die();
                //StartCoroutine(Die());
                //_isAlive = false;
                //return false;
                Destroy(gameObject);
            }

            return true;
        }



        private IEnumerator Die()
        {
            if (TryGetComponent(out Renderer _renderer))
            {
                Color color = _renderer.material.color;
                for (float alpha = 1.0f; alpha >= 0.0f; alpha -= 0.1f)
                {
                    color.a = alpha;
                    _renderer.material.color = color;
                    yield return new WaitForSeconds(0.1f);
                }
            }

            Destroy(gameObject);
        }
    }
}