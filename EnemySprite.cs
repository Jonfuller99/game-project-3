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
    public class EnemySprite: MovingSprite
    {
        private Texture2D texture;

        private Texture2D hitbox;

        private BoudningCircle _bounds; 
        private BoudningCircle viewRadius; 


        public int SpawnIndex;
     
        

        /// <summary>
        /// The boudning volume of the sprite
        /// </summary>
        public BoudningCircle Bounds => _bounds;
        /// <summary>
        /// the direction of the orb
        /// </summary>
        public Direction Direction;

        protected override Vector2 BodySize => new Vector2(32, 32);
        private const int SpriteSize = 32;

        private Vector2 spawnCenter;
        private readonly Random rng = new Random();
        private Vector2 idleDir = Vector2.Zero;
        private double idleTimer;

        private const float IdleSpeed = 20f;     // pixels per second
        private const float ChaseSpeed = 45f;    // slow chase
        private const float LeashDistance = 96f; // how far idle wandering can stray from spawn

        /// <summary>Set by the screen every frame before Update</summary>
        public Vector2 PlayerCenter;

        /// <summary>Shared pathfinding grid, set by the screen</summary>
        public NavGrid Nav;

        public EnemySprite(Vector2 position)
        {
            Position = new Vector2(position.X, position.Y - SpriteSize / 2f);
            _bounds = new BoudningCircle(Position, SpriteSize / 2f);
            viewRadius = new BoudningCircle(Position, 240f);
            spawnCenter = Position;
        }

        /// <summary>
        /// Loads the sprite texture using the provided ContentManager
        /// </summary>
        /// <param name="content">The ContentManager to load with</param>
        public override void LoadContent(ContentManager content)
        {
            texture = content.Load<Texture2D>("enemy_jimbo");
            hitbox = content.Load<Texture2D>("32x32CircleHitBox");
        }


        protected override void OnBlocked()
        {
            idleTimer = 0; // forces a new idle direction next update
        }

        /// <summary>
        /// Updates the sprite's position based on user input
        /// </summary>
        /// <param name="gameTime">The GameTime</param>
        public override void Update(GameTime gameTime, List<BoundingRectangle> solids)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 center = Position;

            Vector2 toPlayer = PlayerCenter - center;
            Vector2 pathDir = Vector2.Zero;
            bool chasing = toPlayer.LengthSquared() <= viewRadius.Radius * viewRadius.Radius
                && Nav.TryGetDirection(center, PlayerCenter, BodySize, out pathDir);

            Vector2 velocity = Vector2.Zero;

            if (chasing)
            {
                velocity = pathDir * ChaseSpeed;
                idleTimer = 0; // pick a fresh idle direction once the player leaves
            }
            else
            {
                idleTimer -= gameTime.ElapsedGameTime.TotalSeconds;
                if (idleTimer <= 0)
                {
                    idleTimer = 1.0 + rng.NextDouble() * 2.0; // 1-3 seconds

                    Vector2 fromSpawn = center - spawnCenter;
                    if (fromSpawn.Length() > LeashDistance)
                    {
                        // too far from home: walk back
                        idleDir = Vector2.Normalize(-fromSpawn);
                    }
                    else if (rng.NextDouble() < 0.3)
                    {
                        idleDir = Vector2.Zero; // stand still sometimes
                    }
                    else
                    {
                        float angle = (float)(rng.NextDouble() * MathHelper.TwoPi);
                        idleDir = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
                    }
                }
                velocity = idleDir * IdleSpeed;
            }

            Slide(velocity * dt, solids);

            center = Position;
            _bounds.Center = center;
            viewRadius.Center = center;
        }          

        /// <summary>Moves one axis at a time so a blocked axis doesn't stop the other</summary>
        private void Slide(Vector2 delta, List<BoundingRectangle> solids)
        {
            if (delta.X != 0) Move(new Vector2(delta.X, 0), solids);
            if (delta.Y != 0) Move(new Vector2(0, delta.Y), solids);
        }

        /// <summary>
        /// Draws the sprite using the supplied SpriteBatch
        /// </summary>
        /// <param name="gameTime">The game time</param>
        /// <param name="spriteBatch">The spritebatch to render with</param>
        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {   
            
            var source = new Rectangle(0, 0, 32, 32);
            spriteBatch.Draw(texture, Position, source, Color.White, 0f,
                    new Vector2(16, 16), 1f, SpriteEffects.None, 0f);

            // Rectangle rect = new ((int)(bounds.Center.X - bounds.Radius), (int)(bounds.Center.Y - bounds.Radius), (int)bounds.Radius*2, (int)bounds.Radius*2);
            // spriteBatch.Draw(hitbox, rect, Color.White);

            // float scale = (viewRadius.Radius * 2f) / 32f;
            // spriteBatch.Draw(hitbox, viewRadius.Center, null, Color.White * 0.4f,
            //     0f, new Vector2(16, 16), scale, SpriteEffects.None, 0f);
            
        }
    }
}