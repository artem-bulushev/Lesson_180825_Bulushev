using ScriptableObjectColor;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Code
{
    public class Brick : MonoBehaviour
    {
        [SerializeField] private float _health = 3.0f;
        public Vector2 BrickSize => new Vector2(3.2f, 1.2f);

        [SerializeField] private MeshRenderer _meshRenderer;
        private bool _isAlive = true;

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
                //StartCoroutine(Die());
                //_isAlive = false;
                //return false;
                Destroy(gameObject);
            }

            return true;
        }


        //private IEnumerator Die()
        //{
        //    if (TryGetComponent(out Renderer renderer))
        //    {
        //        Color color = renderer.material.color;
        //        for (float alpha = 1.0f; alpha >= 0.0f; alpha -= 0.1f)
        //        {
        //            color.a = alpha;
        //            renderer.material.color = color;
        //            yield return new WaitForSeconds(0.1f);
        //        }
        //    }

        //    Destroy(gameObject);
        //}
    }
}