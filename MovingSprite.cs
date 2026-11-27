using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using CollisionExample.Collisions;

namespace game_project_3;

public abstract class MovingSprite
{
    public Vector2 Position;                 // center of the sprite
    public Vector2 WorldSize { get; set; }
    protected Texture2D Texture;

    protected abstract Vector2 BodySize { get; }   // size of the collision box vs. solids

    protected BoundingRectangle Body => new BoundingRectangle(
        Position - BodySize / 2f, BodySize.X, BodySize.Y);

    public abstract void LoadContent(ContentManager content);
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
    public virtual void Update(GameTime gameTime, List<BoundingRectangle> solids) { }

    /// <summary>Called when movement is stopped by a solid or the world edge.</summary>
    protected virtual void OnBlocked() { }

    protected void Move(Vector2 delta, List<BoundingRectangle> solids)
    {
        bool blocked = false;

        Position.X += delta.X;
        foreach (var s in solids)
        {
            var b = Body;
            if (!Overlaps(b, s)) continue;
            Position.X = delta.X > 0 ? s.Left - BodySize.X / 2 : s.Right + BodySize.X / 2;
            blocked = true;
        }

        Position.Y += delta.Y;
        foreach (var s in solids)
        {
            var b = Body;
            if (!Overlaps(b, s)) continue;
            Position.Y = delta.Y > 0 ? s.Top - BodySize.Y / 2 : s.Bottom + BodySize.Y / 2;
            blocked = true;
        }

        if (ClampToWorld()) blocked = true;
        if (blocked) OnBlocked();
    }

    private bool ClampToWorld()
    {
        var old = Position;
        Position.X = MathHelper.Clamp(Position.X, BodySize.X / 2, WorldSize.X - BodySize.X / 2);
        Position.Y = MathHelper.Clamp(Position.Y, BodySize.Y / 2, WorldSize.Y - BodySize.Y / 2);
        return Position != old;
    }

    private static bool Overlaps(BoundingRectangle a, BoundingRectangle b)
    {
        const float eps = 0.01f;
        return a.Left < b.Right - eps && a.Right > b.Left + eps
            && a.Top < b.Bottom - eps && a.Bottom > b.Top + eps;
    }
}