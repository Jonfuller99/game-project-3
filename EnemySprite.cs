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
        private double directionTimer;

        private BoudningCircle _bounds; 
        private BoudningCircle viewRadius; 
     
        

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

        /// <summary>
        /// Creates a new gem sprite
        /// </summary> 
        /// <param name="position">The position of the sprite in the game</param>
        // public EnemySprite(Vector2 position)
        // {
        //     // spawn point = bottom of the sprite
        //     Position = new Vector2(position.X - SpriteSize / 2f, position.Y - SpriteSize);

        //     // keep the hitbox centered on the sprite
        //     _bounds = new BoudningCircle(Position + new Vector2(SpriteSize / 2f), SpriteSize / 2f);

        //     viewRadius = new BoudningCircle(Position + new Vector2(SpriteSize / 2f), 240f);
        // }

        private Vector2 spawnCenter;
        private readonly Random rng = new Random();
        private Vector2 idleDir = Vector2.Zero;
        private double idleTimer;

        private const float IdleSpeed = 20f;     // pixels per second
        private const float ChaseSpeed = 45f;    // slow chase
        private const float LeashDistance = 96f; // how far idle wandering can stray from spawn

        /// <summary>Set by the screen every frame before Update</summary>
        public Vector2 PlayerCenter;

        public EnemySprite(Vector2 position)
        {
            Position = new Vector2(position.X - SpriteSize / 2f, position.Y - SpriteSize);
            Vector2 half = new Vector2(SpriteSize / 2f);

            _bounds = new BoudningCircle(Position + half, SpriteSize / 2f);
            viewRadius = new BoudningCircle(Position + half, 240f);
            spawnCenter = Position + half;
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
            Vector2 half = new Vector2(SpriteSize / 2f);
            Vector2 center = Position + half;

            Vector2 toPlayer = PlayerCenter - center;
            bool chasing = toPlayer.LengthSquared() <= viewRadius.Radius * viewRadius.Radius;

            Vector2 velocity = Vector2.Zero;

            if (chasing)
            {
                if (toPlayer != Vector2.Zero)
                    velocity = Vector2.Normalize(toPlayer) * ChaseSpeed;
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

            Move(velocity * dt, solids);

            center = Position + half;
            _bounds.Center = center;
            viewRadius.Center = center;
        }          

        /// <summary>
        /// Draws the sprite using the supplied SpriteBatch
        /// </summary>
        /// <param name="gameTime">The game time</param>
        /// <param name="spriteBatch">The spritebatch to render with</param>
        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {   
            
            var source = new Rectangle(0, 0, 32, 32);
            spriteBatch.Draw(texture, Position, source, Color.White);

            // Rectangle rect = new ((int)(bounds.Center.X - bounds.Radius), (int)(bounds.Center.Y - bounds.Radius), (int)bounds.Radius*2, (int)bounds.Radius*2);
            // spriteBatch.Draw(hitbox, rect, Color.White);

            float scale = (viewRadius.Radius * 2f) / 32f;
            spriteBatch.Draw(hitbox, viewRadius.Center, null, Color.White * 0.4f,
                0f, new Vector2(16, 16), scale, SpriteEffects.None, 0f);
            
        }
    }
}