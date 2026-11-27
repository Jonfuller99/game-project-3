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
        private int borderMinX = 0;
        private int borderMinY = 0;
        private int borderMaxX = 800;
        private int borderMaxY = 480;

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
        public EnemySprite(Vector2 position)
        {
            // spawn point = bottom of the sprite
            Position = new Vector2(position.X - SpriteSize / 2f, position.Y - SpriteSize);

            // keep the hitbox centered on the sprite
            _bounds = new BoudningCircle(Position + new Vector2(SpriteSize / 2f), SpriteSize / 2f);

            viewRadius = new BoudningCircle(Position + new Vector2(SpriteSize / 2f), 240f);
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
            // e.g. turn around when hitting a wall instead of pinning to the edge
            switch (Direction)
            {
                case Direction.Up:
                    Direction = Direction.Down;
                    break;
                case Direction.Down:
                    Direction = Direction.Up;
                    break;
                case Direction.Right:
                    Direction = Direction.Left;
                    break;
                case Direction.Left:
                    Direction = Direction.Right;
                    break;                
            }
        }

        /// <summary>
        /// Updates the sprite's position based on user input
        /// </summary>
        /// <param name="gameTime">The GameTime</param>
        public override void Update(GameTime gameTime, List<BoundingRectangle> solids)
        {
            directionTimer += gameTime.ElapsedGameTime.TotalSeconds;
            if(directionTimer > 2.0)
            {
                switch (Direction)
                {
                    case Direction.Up:
                        Direction = Direction.Down;
                        break;
                    case Direction.Down:
                        Direction = Direction.Right;
                        break;
                    case Direction.Right:
                        Direction = Direction.Left;
                        break;
                    case Direction.Left:
                        Direction = Direction.Up;
                        break;                
                }
                directionTimer -= 2.0;
            }

            float movementSpeed = 3;

       
            Vector2 delta =  new Vector2(1, -1);


            
            // Move enemy
            switch(Direction)
            {
                    case Direction.Up:
                        delta.Y -= movementSpeed;
                        break;
                    case Direction.Down:
                        delta.Y += movementSpeed;
                        break;
                    case Direction.Right:
                        delta.X += movementSpeed;
                        break;
                    case Direction.Left:
                        delta.X -= movementSpeed;
                        break;                
            }

            Position.X = MathHelper.Clamp(Position.X, borderMinX, borderMaxX);
            Position.Y = MathHelper.Clamp(Position.Y, borderMinY, borderMaxY);

            Move(delta * (float)gameTime.ElapsedGameTime.TotalSeconds, solids);
            _bounds.Center = Position;
            viewRadius.Center = Position;
            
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