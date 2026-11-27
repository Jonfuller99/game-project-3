using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace game_project_3
{
    public class ArrowSprite : ProjectileSprite
    {
        private const float SCALE = 0.25f;
        private const float ART_ANGLE = 0f; // direction the arrow art points (0 = right)

        public ArrowSprite(Texture2D texture, Vector2 position, Vector2 direction)
            : base(texture, position, direction, speed: 300f, hitboxSize: new Vector2(6, 6))
        {
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            if (!IsAlive) return;

            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
            spriteBatch.Draw(texture, Position, null, Color.White, Rotation - ART_ANGLE,
                origin, SCALE, SpriteEffects.None, 0.9f);
        }
    }
}