using Microsoft.Xna.Framework.Graphics;

namespace AwakenedReality.GameObjects.Items.Weapons.Ranged;

public class WoodenShortbow
{
    private int Damage;
    private int ProjectileID;
    private int ProjectileAIID;

    // do dodania póżniej
    //private Texture2D Sprite { get; set; }

    public WoodenShortbow()
    {
        Damage = 10;
        ProjectileID = 0;
        ProjectileAIID = 0;
    }
}
