using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;
using GameScreens;
using Input;

namespace Screens
{
    /// <summary>
    /// Shown when the player dies. Press Enter to restart.
    /// </summary>
    public class DeathScreen : GameScreen
    {
        private const string PromptText = "Press Enter to restart";
        private const float Margin = 16f;

        private ContentManager _content;
        private SpriteBatch _spriteBatch;
        private SpriteFont _font;
        private Texture2D _deathScreen;
        private readonly InputAction _restartAction;

        public DeathScreen()
        {
            TransitionOnTime = TimeSpan.FromSeconds(0.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.25);
            IsPopup = true;   // keeps the frozen level visible behind the dim overlay

            _restartAction = new InputAction(null, new[] { Keys.Enter }, true);
        }

        public override void Activate(bool instancePreserved)
        {
            if (_content == null)
                _content = new ContentManager(ScreenManager.Game.Services, "Content");

            _font = _content.Load<SpriteFont>("gamefont");
            _deathScreen = _content.Load<Texture2D>("death_screen");
            _spriteBatch = new SpriteBatch(ScreenManager.GraphicsDevice);

        }

        public override void Unload()
        {
            _content?.Unload();
        }

        public override void HandleInput(GameTime gameTime, InputState input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            PlayerIndex player;
            if (_restartAction.Occurred(input, ControllingPlayer, out player))
            {
                LoadingScreen.Load(ScreenManager, true, ControllingPlayer, new GameplayScreen());
            }
        }

        public override void Draw(GameTime gameTime)
        {
            var viewport = ScreenManager.GraphicsDevice.Viewport;
            Vector2 textSize = _font.MeasureString(PromptText);
            Vector2 textPos = new Vector2(
                viewport.Width - textSize.X - Margin,
                viewport.Height - textSize.Y - Margin);

            _spriteBatch.Begin();

            // full-screen death art, scaled to whatever the window size is, fading in with the transition
            _spriteBatch.Draw(_deathScreen, new Rectangle(0, 0, viewport.Width, viewport.Height),
                Color.White * TransitionAlpha);

            _spriteBatch.DrawString(_font, PromptText, textPos, Color.White * TransitionAlpha);

            _spriteBatch.End();
        }
    }
}