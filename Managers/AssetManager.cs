using System.Collections.Generic;
using AwakenedReality.Enums;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace AwakenedReality.Managers;

public class AssetManager
{
    private Dictionary<SpriteID, Texture2D> sprites = new();

    public AssetManager(ContentManager content)
    {
        sprites[SpriteID.Player] = content.Load<Texture2D>("Sprites/player");
        sprites[SpriteID.Arrow] = content.Load<Texture2D>("Sprites/arrow");
    }

    public Texture2D Get(SpriteID id)
    {
        return sprites[id];
    }
}
