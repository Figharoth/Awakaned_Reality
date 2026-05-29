using System;
using AwakenedReality.GameObjects.Projectiles;

namespace AwakenedReality.AIs.ProjectileAIs;

public class ArrowAI
{
    private Projectile Projectile;

    public ArrowAI(Projectile projectile)
    {
        this.Projectile = projectile;
    }

    public void MoveProjectile()
    {
        //Console.WriteLine(Projectile.Direction);
        Projectile.CurrentPosition += Projectile.Direction * Projectile.BaseSpeed;
    }
}
