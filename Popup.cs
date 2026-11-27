using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace game_project_3
{
    public class Popup
    {
        private string _text = "";
        private float _timer;
        private float _duration;
        private const float FADE_TIME = 0.4f;

        public void Show(string text, float duration = 3f)
        {
            if (_timer > 0f && _text == text) return;
            _text = text;
            _duration = duration;
            _timer = duration;
        }

        public void Update(GameTime gameTime)
        {
            if (_timer > 0f) _timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void Draw(SpriteBatch sb, SpriteFont font, Texture2D pixel, Viewport vp)
        {
            if (_timer <= 0f) return;

            // fade in at the start, fade out at the end
            float elapsed = _duration - _timer;
            float alpha = Math.Min(
                MathHelper.Clamp(elapsed / FADE_TIME, 0f, 1f),
                MathHelper.Clamp(_timer / FADE_TIME, 0f, 1f));

            Vector2 size = font.MeasureString(_text);
            Vector2 pos = new Vector2((vp.Width - size.X) / 2f, vp.Height * 0.15f);

            var box = new Rectangle((int)pos.X - 16, (int)pos.Y - 8,
                                    (int)size.X + 32, (int)size.Y + 16);

            sb.Draw(pixel, box, Color.Black * 0.6f * alpha);
            sb.DrawString(font, _text, pos, Color.White * alpha);
        }
    }
}