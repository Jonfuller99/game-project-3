﻿using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using CollisionExample.Collisions;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace game_project_3
{
    /// <summary>
    /// A class representing a jet
    /// </summary>
    public class TripSprite
    {
        private Game game;
        private GamePadState gamePadState;

        private const float ANIMATION_SPEED = 0.2f;

        private double animationTimer;

        private int animationFrame;

        private KeyboardState keyboardState;

        protected KeyboardState priorKeyboardState;

        private Texture2D texture;

        private Texture2D hitbox;
        private Texture2D _bow;
        private bool _hasBow;


        private const float BOW_SCALE = 0.25f;
        private const float BOW_DISTANCE = 6f;                        // how far the bow sits out from the hand
        private const float BOW_ART_ANGLE = -3 * MathHelper.PiOver4;  // direction the art faces (up-left)
        private static readonly Vector2 HAND_OFFSET = new Vector2(6, 2); // from player center, when facing right

        private Vector2 _bowPosition;
        private float _bowRotate;
        private SpriteEffects _bowEffects;

        private Texture2D _arrow;
        private MouseState _priorMouse;
        private float _shootTimer;
        private float _aimAngle;
        private const float SHOOT_COOLDOWN = 0.35f;

        public List<ArrowSprite> Arrows { get; } = new List<ArrowSprite>();


        private bool flipped;

        private Direction direction;

        public Vector2 position;
        
        private BoundingRectangle bounds = new BoundingRectangle(new Vector2(50 - 16, 430-16), 32, 32);

        /// <summary>
        /// The boudning volume of the sprite
        /// </summary>
        public BoundingRectangle Bounds => bounds;


        /// <summary>
        /// The boudning volume of the sprite
        /// </summary>
        public bool HasBow 
        {
            get
            { 
                return _hasBow;
            } 
            set
            {
                _hasBow = value;
            }
        }

        /// <summary>
        /// The color to blend with the ghost
        /// </summary>
        public Color Color {get; set;} = Color.White;
        public Vector2 WorldSize {get; set;}


        public TripSprite(Game game)
        {
            this.game = game;            
        }

        /// <summary>
        /// Loads the sprite texture using the provided ContentManager
        /// </summary>
        /// <param name="content">The ContentManager to load with</param>
        public void LoadContent(ContentManager content)
        {
            texture = content.Load<Texture2D>("Trip");
            hitbox = content.Load<Texture2D>("32x32HitBox");

            _bow = content.Load<Texture2D>("bow");

            _arrow = content.Load<Texture2D>("arrow");
            
        }


        /// <summary>
        /// Updates the sprite's position based on user input
        /// </summary>
        /// <param name="gameTime">The GameTime</param>
        public void Update(GameTime gameTime,  List<BoundingRectangle> solids, Vector2 aimTarget)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _shootTimer -= dt;

            MouseState mouse = Mouse.GetState();
            bool clicked = mouse.LeftButton == ButtonState.Pressed && _priorMouse.LeftButton == ButtonState.Released;

            gamePadState = GamePad.GetState(0);
            keyboardState = Keyboard.GetState();
            float movementSpeed = 3;

            // Apply the gamepad movement with inverted Y axis
            Vector2 delta = gamePadState.ThumbSticks.Left * new Vector2(1, -1);
            if (gamePadState.ThumbSticks.Left.X < 0) flipped = true;
            if (gamePadState.ThumbSticks.Left.X > 0) flipped = false;

            // Apply keyboard movement
            if (keyboardState.IsKeyDown(Keys.Up) || keyboardState.IsKeyDown(Keys.W))
            {
                delta.Y -= movementSpeed;
                direction = Direction.Up;
                
            } 
            if (keyboardState.IsKeyDown(Keys.Down) || keyboardState.IsKeyDown(Keys.S))
            {
                delta.Y += movementSpeed;
                direction = Direction.Down;
                
            } 
            if (keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(Keys.A))
            { 
                delta.X -= movementSpeed;
                flipped = true;
                direction = Direction.Left;

            }
            if (keyboardState.IsKeyDown(Keys.Right) || keyboardState.IsKeyDown(Keys.D))
            {
                delta.X += movementSpeed;
                flipped = false;
                direction = Direction.Right;
                
            }


            
            
            bool isMoving = delta != Vector2.Zero;

            if(isMoving)
            {
                UpdateAnimation(gameTime);

            }
            else
            {
                animationFrame = 0;
                animationTimer = 0;
            }



            Move(delta, solids);

            if (keyboardState.IsKeyDown(Keys.Space) && priorKeyboardState.IsKeyUp(Keys.Space))
            {
                Vector2 step = direction switch
                {
                    Direction.Up => new Vector2(0, -5),
                    Direction.Down => new Vector2(0, 5),
                    Direction.Left => new Vector2(-5, 0),
                    Direction.Right => new Vector2(5, 0),
                    _ => Vector2.Zero
                };

                for (int i = 0; i < 10; i++) Move(step, solids);
            }

            priorKeyboardState = keyboardState;


            // update the bounding box center
            position.X = MathHelper.Clamp(position.X, bounds.Width / 2, WorldSize.X - bounds.Width / 2);
            position.Y = MathHelper.Clamp(position.Y, bounds.Height / 2, WorldSize.Y - bounds.Height / 2);
            SyncBounds();

            if (_hasBow)
            {
                flipped = aimTarget.X < position.X; // player faces the cursor

                Vector2 hand = position + new Vector2(flipped ? -HAND_OFFSET.X : HAND_OFFSET.X, HAND_OFFSET.Y);
                Vector2 aim = aimTarget - hand;

                if (aim.LengthSquared() > 1f)
                {
                    float angle = MathF.Atan2(aim.Y, aim.X);

                    float artAngle = flipped ? MathF.PI - BOW_ART_ANGLE : BOW_ART_ANGLE;

                    _bowRotate = angle - artAngle;
                    _bowEffects = flipped ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                    _bowPosition = hand + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * BOW_DISTANCE;
                }
            }

            if (_hasBow && clicked && _shootTimer <= 0f)
            {
                Vector2 dir = new Vector2(MathF.Cos(_aimAngle), MathF.Sin(_aimAngle));
                Arrows.Add(new ArrowSprite(_arrow, _bowPosition, dir));
                _shootTimer = SHOOT_COOLDOWN;
            }
            _priorMouse = mouse;

            for (int i = Arrows.Count - 1; i >= 0; i--)
            {
                Arrows[i].Update(gameTime, solids);

                // die when leaving the map
                var p = Arrows[i].Position;
                if (p.X < 0 || p.Y < 0 || p.X > WorldSize.X || p.Y > WorldSize.Y) Arrows[i].Kill();

                if (!Arrows[i].IsAlive) Arrows.RemoveAt(i);
            }


            
        }


        private void UpdateAnimation(GameTime gameTime)
        {
            animationTimer += gameTime.ElapsedGameTime.TotalSeconds;
            if(animationTimer > ANIMATION_SPEED)
            {
                animationFrame++;
                if (animationFrame > 3) animationFrame = 0;
                animationTimer -= ANIMATION_SPEED;
            }
        }

        /// <summary>
        /// update the bounding box center
        /// </summary>
        private void SyncBounds()
        {
            bounds.X = position.X - bounds.Width / 2;
            bounds.Y = position.Y - bounds.Height / 2;
        }

        private void Move(Vector2 delta, List<BoundingRectangle> solids)
        {
            // Horizontal
            position.X += delta.X;
            SyncBounds();
            foreach (var solid in solids)
            {
                if (!Overlaps(bounds, solid)) continue;
                if (delta.X > 0) position.X = solid.Left - bounds.Width / 2;
                else if (delta.X < 0) position.X = solid.Right + bounds.Width / 2;
                SyncBounds();
            }

            // Vertical
            position.Y += delta.Y;
            SyncBounds();
            foreach (var solid in solids)
            {
                if (!Overlaps(bounds, solid)) continue;
                if (delta.Y > 0) position.Y = solid.Top - bounds.Height / 2;
                else if (delta.Y < 0) position.Y = solid.Bottom + bounds.Height / 2;
                SyncBounds();
            }
        }

        private static bool Overlaps(BoundingRectangle a, BoundingRectangle b)
        {
            const float epsilon = 0.01f; // ignore float error when sitting flush
            return a.Left < b.Right - epsilon
                && a.Right > b.Left + epsilon
                && a.Top < b.Bottom - epsilon
                && a.Bottom > b.Top + epsilon;
        }

        /// <summary>
        /// Draws the sprite using the supplied SpriteBatch
        /// </summary>
        /// <param name="gameTime">The game time</param>
        /// <param name="spriteBatch">The spritebatch to render with</param>
        public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            SpriteEffects spriteEffects = (flipped) ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            

            

            var source = new Rectangle(animationFrame * 32, 0, 32, 32);
            
            spriteBatch.Draw(texture, position, source, Color, 0, new Vector2(16, 16), 1f, spriteEffects, 0);

            if(_hasBow)
            {
                Vector2 bowOrigin = new Vector2(_bow.Width / 2f, _bow.Height / 2f);
                spriteBatch.Draw(_bow, _bowPosition, null, Color.White, _bowRotate,
                    bowOrigin, BOW_SCALE, _bowEffects, 1f);
                

                foreach (var arrow in Arrows) arrow.Draw(gameTime, spriteBatch);
            }
            
            
            // Show Hitbox
            // Rectangle rect = new ((int)bounds.X, (int)bounds.Y, (int)bounds.Width, (int)bounds.Height);
            // spriteBatch.Draw(hitbox, rect, Color.White);
        }



    }
}