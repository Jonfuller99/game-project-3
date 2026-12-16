using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using CollisionExample.Collisions;

namespace game_project_3
{
    /// <summary>
    /// A big, fast, tanky enemy that wanders, chases, and occasionally dashes
    /// </summary>
    public class BruteSprite : MovingSprite
    {
        private const int SpriteSize = 32;
        private const float DrawScale = 1.5f;                       // 48px on screen
        private const float BodyDiameter = SpriteSize * DrawScale;  // 48

        // Movement (enemies: idle 20, chase 45)
        private const float IdleSpeed = 50f;
        private const float ChaseSpeed = 110f;
        private const float LeashDistance = 160f;
        private const float ViewRadius = 300f;

        // Dash (same step-burst as TripSprite, aimed at the player)
        private const int DashSteps = 10;
        private const float DashStepSize = 5f;
        private const float DashRange = 220f;       // only dash when the player is this close
        private const float DashWindup = 0.4f;      // brief telegraph before the dash
        private const float DashCooldownMin = 3f;
        private const float DashCooldownMax = 6f;

        private BoudningCircle _bounds;
        private Vector2 spawnCenter;
        private readonly Random rng = new Random();

        private Vector2 idleDir = Vector2.Zero;
        private double idleTimer;

        private float dashCooldown;
        private float windupTimer;      // > 0 while winding up
        private bool windingUp;

        /// <summary>Set by the screen every frame before Update (player's center)</summary>
        public Vector2 PlayerCenter;

        /// <summary>Shared pathfinding grid, set by the screen</summary>
        public NavGrid Nav;

        public BoudningCircle Bounds => _bounds;

        protected override Vector2 BodySize => new Vector2(BodyDiameter, BodyDiameter);

        public BruteSprite(Vector2 spawnPoint)
        {
            // spawn point = bottom-center of the sprite, Position = center
            Position = new Vector2(spawnPoint.X, spawnPoint.Y - BodyDiameter / 2f);
            spawnCenter = Position;

            _bounds = new BoudningCircle(Position, BodyDiameter / 2f);

            MaxHealth = 10;
            Health = 10;
            InvulnDuration = 0.1f;   // short hit flash, also stops one arrow double-hitting

            dashCooldown = DashCooldownMin + (float)rng.NextDouble() * (DashCooldownMax - DashCooldownMin);
        }

        public override void LoadContent(ContentManager content)
        {
            Texture = content.Load<Texture2D>("brute");
        }

        protected override void OnBlocked()
        {
            idleTimer = 0; // pick a new idle direction after hitting something
        }

        public override void Update(GameTime gameTime, List<BoundingRectangle> solids)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            TickInvuln(dt);
            dashCooldown -= dt;

            Vector2 toPlayer = PlayerCenter - Position;
            float distSq = toPlayer.LengthSquared();
            Vector2 pathDir = Vector2.Zero;
            bool chasing = distSq <= ViewRadius * ViewRadius
                && Nav.TryGetDirection(Position, PlayerCenter, BodySize, out pathDir);

            Vector2 velocity = Vector2.Zero;

            if (windingUp)
            {
                // stand still, then dash at wherever the player is now
                windupTimer -= dt;
                if (windupTimer <= 0f)
                {
                    windingUp = false;
                    if (toPlayer != Vector2.Zero)
                    {
                        Vector2 step = Vector2.Normalize(toPlayer) * DashStepSize;
                        for (int i = 0; i < DashSteps; i++) Slide(step, solids);
                    }
                    dashCooldown = DashCooldownMin + (float)rng.NextDouble() * (DashCooldownMax - DashCooldownMin);
                }
            }
            else if (chasing)
            {
                velocity = pathDir * ChaseSpeed;
                idleTimer = 0;

                if (dashCooldown <= 0f && distSq <= DashRange * DashRange)
                {
                    windingUp = true;
                    windupTimer = DashWindup;
                }
            }
            else
            {
                idleTimer -= dt;
                if (idleTimer <= 0)
                {
                    idleTimer = 0.5 + rng.NextDouble() * 1.5;

                    Vector2 fromSpawn = Position - spawnCenter;
                    if (fromSpawn.Length() > LeashDistance)
                    {
                        idleDir = Vector2.Normalize(-fromSpawn);
                    }
                    else if (rng.NextDouble() < 0.2)
                    {
                        idleDir = Vector2.Zero;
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

            _bounds.Center = Position;
        }

        /// <summary>Moves one axis at a time so a blocked axis doesn't stop the other</summary>
        private void Slide(Vector2 delta, List<BoundingRectangle> solids)
        {
            if (delta.X != 0) Move(new Vector2(delta.X, 0), solids);
            if (delta.Y != 0) Move(new Vector2(0, delta.Y), solids);
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            var source = new Rectangle(0, 0, SpriteSize, SpriteSize);

            Color tint = Color.White;
            if (windingUp)
                tint = Color.Orange;                                   // telegraph the dash
            else if (IsInvulnerable)
                tint = Color.Red * 0.6f;                               // hit flash

            spriteBatch.Draw(Texture, Position, source, tint, 0f,
                new Vector2(SpriteSize / 2f), DrawScale, SpriteEffects.None, 0f);
        }
    }
}