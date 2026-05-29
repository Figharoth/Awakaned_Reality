using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AwakenedReality.Player;

public class PlayerCharacter
{
    public int Health { get; set; }

    public float MovementSpeed { get; set; }

    public Vector2 PlayerPosition { get; set; }
    
    public Texture2D Sprite { get; }

    // żeby strzała pojawiała się w środku gracza, póżniej można ustawić żeby była w środku przedmiotu
    public Vector2 Center => PlayerPosition + new Vector2(Sprite.Width / 2f, Sprite.Height / 2f);

    public PlayerCharacter(Texture2D sprite)
    {
        Health = 100;
        MovementSpeed = 5.0f;
        PlayerPosition = Vector2.Zero;
        Sprite = sprite;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Sprite, PlayerPosition, Color.White);
    }
}
