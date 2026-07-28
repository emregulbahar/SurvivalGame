namespace SurvivalGame.Combat
{
    /// <summary>
    /// Hasar alabilen her şeyin (oyuncu, düşman, kırılabilir obje vs.) uygulaması gereken arayüz.
    /// Mermi gibi objeler hedefin gerçek tipini bilmeden hasar verebilir.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(int amount);
    }
}
