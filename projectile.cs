using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using CollisionExample.Collisions;

namespace game_project_3
{


    
    


    /// <summary>
    /// A class representing a damage orb sprite sprite
    /// </summary>
    public abstract class ProjectileSprite
    {
        protected readonly Texture2D texture;
        private BoundingRectangle bounds;
        private readonly Vector2 _hitboxSize;
        private float _age;

        public BoundingRectangle Bounds => bounds;

        /// <summary>Center of the projectile in world space</summary>
        public Vector2 Position;

        public Vector2 Velocity;

        /// <summary>Angle the projectile is travelling, 0 = right</summary>
        public float Rotation => MathF.Atan2(Velocity.Y, Velocity.X);

        /// <summary>Seconds before it disappears on its own</summary>
        public float Lifetime { get; set; } = 2f;

        public int Damage { get; set; } = 1;

        public bool IsAlive { get; private set; } = true;

        

       protected ProjectileSprite(Texture2D texture, Vector2 position, Vector2 direction,
                                   float speed, Vector2 hitboxSize)
        {
            this.texture = texture;
            Position = position;
            _hitboxSize = hitboxSize;

            if (direction != Vector2.Zero) direction.Normalize();
            Velocity = direction * speed;

            bounds = new BoundingRectangle(position - hitboxSize / 2f, hitboxSize.X, hitboxSize.Y);
        }

        public virtual void Update(GameTime gameTime, List<BoundingRectangle> solids)
        {
            if (!IsAlive) return;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Position += Velocity * dt;
            SyncBounds();

            _age += dt;
            if (_age >= Lifetime)
            {
                Kill();
                return;
            }

            foreach (var solid in solids)
            {
                if (bounds.CollidesWith(solid))
                {
                    OnHitSolid();
                    return;
                }
            }
        }

        /// <summary>Call when it hits an enemy, wall, or leaves the world</summary>
        public virtual void Kill() => IsAlive = false;

        /// <summary>Override for impact effects, bouncing, etc.</summary>
        protected virtual void OnHitSolid() => Kill();

        private void SyncBounds()
        {
            bounds.X = Position.X - _hitboxSize.X / 2f;
            bounds.Y = Position.Y - _hitboxSize.Y / 2f;
        }

        public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
    }
}
