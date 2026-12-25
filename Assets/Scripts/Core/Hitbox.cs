using System;
using UnityEngine;

namespace Core
{
    public class Hitbox : MonoBehaviour
    {
        public float damageMultiplier = 1f;

        private IDamageable target;
        
        public void Awake()
        {
            target = GetComponentInParent<IDamageable>();
        }

        public void Hit(float baseDamage)
        {
            float totalDamage = baseDamage * damageMultiplier;
            target.TakeDamage(totalDamage);
        }
    }
}