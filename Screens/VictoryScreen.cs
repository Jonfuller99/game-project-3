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
    /// Shown when the brute is killed. Press Enter to play again.
    /// </summary>
    public class VictoryScreen : GameScreen
    {
        private const string PromptText = "Press Enter to play again";
        private const float Margin = 16f;

        private ContentManager _content;
        private SpriteBatch _spriteBatch;
        private SpriteFont _font;
        private Texture2D _victoryScreen;
        private readonly InputAction _playAgainAction;

        public VictoryScreen()
        {
            TransitionOnTime = TimeSpan.FromSeconds(0.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.25);
            IsPopup = true;   // keeps the level frozen underneath

            _playAgainAction = new InputAction(null, new[] { Keys.Enter }, true);
        }

        public override void Activate(bool instancePreserved)
        {
            if (_content == null)
                _content = new ContentManager(ScreenManager.Game.Services, "Content");

            _font = _content.Load<SpriteFont>("gamefont");
            _victoryScreen = _content.Load<Texture2D>("victoryScreen");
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
            if (_playAgainAction.Occurred(input, ControllingPlayer, out player))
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

            // full-screen victory art, scaled to whatever the window size is, fading in with the transition
            _spriteBatch.Draw(_victoryScreen, new Rectangle(0, 0, viewport.Width, viewport.Height),
                Color.White * TransitionAlpha);

            _spriteBatch.DrawString(_font, PromptText, textPos, Color.White * TransitionAlpha);

            _spriteBatch.End();
        }
    }
}