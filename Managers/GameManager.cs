using System.Collections.Generic;
using AwakenedReality.Enums;
using AwakenedReality.GameObjects.Projectiles;
using AwakenedReality.AIs.ProjectileAIs;
using AwakenedReality.Player;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace AwakenedReality.Managers;

public class GameManager
{  
    private PlayerCharacter Player;
    private InputManager Input;
    private Projectile projectile;
    private AssetManager Assets;
    private ArrowAI arrowAI;
    private readonly List<Projectile> Projectiles = [];

    public GameManager(PlayerCharacter player, InputManager input, AssetManager assets)
    {
        this.Player = player;
        this.Input = input;
        this.Assets = assets;
    }

    private void Shoot()
    {
        // zmienić tutaj żeby dawało spriteID z itemu trzymanego
        projectile = new Projectile(Assets.Get(SpriteID.Arrow));
        projectile.CurrentPosition = Player.Center;
        projectile.Direction = Vector2.Normalize(Input.MouseVectorPosition - Player.PlayerPosition);
        // Console.WriteLine("Before: " + projectile.Direction);
        // Console.WriteLine("Length: " + projectile.Direction.Length());
        Projectiles.Add(projectile);
        projectile.UpdateRotation();
    }

    private void UpdateProjectiles()
    {   
        //Console.WriteLine("Works");
        foreach (var projectile_j in Projectiles)
        {
            arrowAI = new ArrowAI(projectile_j);
            arrowAI.MoveProjectile();
        }
    }

    public void Update()
    {
        Player.PlayerPosition += Input.Direction * Player.MovementSpeed;
        //Console.WriteLine("Gracz");
        //Console.WriteLine(Player.PlayerPosition);
        if (Input.LeftButtonTapped)
        {
            Shoot();
        }
        if (Projectiles.Count != 0)
        {
            UpdateProjectiles();
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var projectile in Projectiles)
        {
            Vector2 origin = new Vector2(
                projectile.Sprite.Width / 2f,
                projectile.Sprite.Height / 2f
            );

            spriteBatch.Draw(
                projectile.Sprite,
                projectile.CurrentPosition,
                null,                   // source rectangle
                Color.White,
                projectile.Rotation,    // rotation
                origin,                 // punkt obrotu
                1f,                     // scale
                SpriteEffects.None,
                0f                      // layer depth
            );
        }
    }
}
