using Core;
using UnityEngine;

namespace DefaultNamespace
{
    public class Wall : MonoBehaviour, IDamageable
    {
        public float hp = 100f;
        
        public void TakeDamage(float totalDamage)
        {
            hp -= totalDamage;
            if (hp <= 0f) Death();
        }

        public void Death()
        {
            Destroy(gameObject);
        }
    }
}