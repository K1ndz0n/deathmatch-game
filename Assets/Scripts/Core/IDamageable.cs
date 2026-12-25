namespace Core
{
    public interface IDamageable
    {
        void TakeDamage(float totalDamage);
        void Death();
    }
}