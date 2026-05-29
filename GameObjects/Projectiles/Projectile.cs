using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AwakenedReality.GameObjects.Projectiles;

public class Projectile
{
    public Vector2 CurrentPosition { get; set; }
    public Vector2 Direction { get; set; }
    public float BaseSpeed { get; set; }
    public float LifeTime { get; set; }
    public float Rotation { get; set; }
    public Texture2D Sprite { get; set; }

    public Projectile(Texture2D sprite)
    {
        Direction = Vector2.One;
        BaseSpeed = 1.0f;
        LifeTime = 5.0f;
        CurrentPosition = Vector2.Zero;
        Sprite = sprite;
    }

    public void UpdateRotation()
    {
        Rotation = MathF.Atan2(Direction.Y, Direction.X);
    }
}
