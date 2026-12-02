using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace game_project_3
{
    /// <summary>
    /// Draws the health hearts (top right) and the gem counter (top left)
    /// </summary>
    public class Hud
    {

        private const int HeartFrameSize = 64;
        private const int HeartFrameCount = 3;
        private const float HeartFrameTime = 0.15f;       // seconds per frame
        private const float HeartStagger = 0.1f;          // delay between neighbors so they ripple
        private const float HeartScale = 1f;            // 64px art drawn at 32px
        private const float HeartSpacing = 4f;
        private const float Margin = 8f;
        private const float GemIconSize = 32f;

        private const int GemFrameWidth = 32;    // size of ONE frame in the gem sheet
        private const int GemFrameHeight = 32;

        private Texture2D _heart;
        private Texture2D _emptyHeart;
        private Texture2D _gemIcon;
        private double _timer;

        public void LoadContent(ContentManager content)
        {
            _heart = content.Load<Texture2D>("heart");
            _emptyHeart = content.Load<Texture2D>("empty_heart");
            _gemIcon = content.Load<Texture2D>("BlueGem");
        }

        public void Update(GameTime gameTime)
        {
            _timer += gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont font, Viewport viewport,
                         int health, int maxHealth, int gems)
        {
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            // Gems: icon + number, top left
            var gemSource = new Rectangle(0, 0, GemFrameWidth, GemFrameHeight);
            float gemScale = GemIconSize / GemFrameHeight;

            spriteBatch.Draw(_gemIcon, new Vector2(Margin, Margin), gemSource, Color.White,
                0f, Vector2.Zero, gemScale, SpriteEffects.None, 0f);

            string text = gems.ToString();
            Vector2 textSize = font.MeasureString(text);
            Vector2 textPos = new Vector2(
                Margin + GemFrameWidth * gemScale + 6f,
                Margin + (GemIconSize - textSize.Y) / 2f);
            spriteBatch.DrawString(font, text, textPos, Color.Black);

            // Hearts: right-aligned, top right
            float heartSize = HeartFrameSize * HeartScale;
            float totalWidth = maxHealth * heartSize + (maxHealth - 1) * HeartSpacing;
            float startX = viewport.Width - Margin - totalWidth;

            for (int i = 0; i < maxHealth; i++)
            {
                Vector2 pos = new Vector2(startX + i * (heartSize + HeartSpacing), Margin);

                if (i < health)
                {
                    int frame = (int)((_timer + i * HeartStagger) / HeartFrameTime) % HeartFrameCount;
                    var source = new Rectangle(frame * HeartFrameSize, 0, HeartFrameSize, HeartFrameSize);
                    spriteBatch.Draw(_heart, pos, source, Color.White, 0f,
                        Vector2.Zero, HeartScale, SpriteEffects.None, 0f);
                }
                else
                {
                    spriteBatch.Draw(_emptyHeart, pos, null, Color.White, 0f,
                        Vector2.Zero, HeartScale, SpriteEffects.None, 0f);
                }
            }

            spriteBatch.End();
        }
    }
}