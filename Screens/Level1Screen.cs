using CollisionExample.Collisions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using System.IO;
using System.Collections.Generic;
using System;
using Particles;
using GameScreens;
using Input;
using Microsoft.Xna.Framework.Content;
using System.Threading;
using game_project_3;
using System.Runtime.CompilerServices;

namespace Screens
{

    public class Level1Screen : GameScreen
    {
        private Game game;
        private ContentManager _content;

        private readonly Hud _hud = new Hud();
        private SpriteFont _gameFont;

        private Vector2 _playerPosition = new Vector2(100, 100);
        private Vector2 _enemyPosition = new Vector2(100, 100);

        private SpriteBatch _spriteBatch;
    
        private Popup _popup = new Popup();

        private KeyboardState _prevKeys;
        public Tilemap _tilemap;

        private TripSprite characterPlaceHolder;

        private const float Zoom = 3f;

        public int gemsCollected;
        public SoundEffect gemPickup;
        public SoundEffect death;
        public SoundEffect hitmarker;
        private List<BoundingRectangle> _solids;

        private List<GemSprite> gems = new List<GemSprite>();
        private List<Vector2> _gemPoints;

        private List<EnemySprite> enemies = new List<EnemySprite>();
        private List<Vector2> _enemyPoints;


        private List<BruteSprite> brutes = new List<BruteSprite>();
        private List<Vector2> _brutePoints;

        private List<BoundingRectangle> _backHomeAreas;
        private List<BoundingRectangle> _lockedAreas;

        private bool _deathShown;
        
        private bool _wasInArea;
        
        



        private readonly Random _random = new Random();

        private float _pauseAlpha;
        private readonly InputAction _pauseAction;

        private readonly GameProgress _progress;
        private Texture2D _pixel;
        private bool _bruteDeadShown;
        private bool _hadBrutes;

        public Level1Screen(TripSprite player, GameProgress progress)
        {
            _progress = progress;
            characterPlaceHolder = player;

            TransitionOnTime = TimeSpan.FromSeconds(1.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);

            _pauseAction = new InputAction(
                new[] { Buttons.Start, Buttons.Back },
                new[] { Keys.Back }, true);
        }

        // Load graphics content for the game
        public override void Activate(bool instancePreserved)
        {
                game = ScreenManager.Game;

                _hud.LoadContent(game.Content);

                // _rain = new RainParticleSystem(game) ;
                // game.Components.Add(_rain);
                // characterPlaceHolder = new(game);

            
                if (_content == null)
                    _content = new ContentManager(ScreenManager.Game.Services, "Content");

                _gameFont = _content.Load<SpriteFont>("gamefont");

             

                // once the load has finished, we use ResetElapsedTime to tell the game's
                // timing mechanism that we have just finished a very long frame, and that
                // it should not try to catch up.
                ScreenManager.Game.ResetElapsedTime();
            
                _spriteBatch = new SpriteBatch(game.GraphicsDevice);
                // _gameFont = game.Content.Load<SpriteFont>("File");

                gemPickup = game.Content.Load<SoundEffect>("gem_pickup");
                
                death = game.Content.Load<SoundEffect>("hit");
                hitmarker = game.Content.Load<SoundEffect>("hitmarker");
                
                
                _tilemap = new Tilemap(Path.Combine(game.Content.RootDirectory, "level1.tmx"), "Tileset_Interior Wood_Gnomenlied");
                _tilemap.LoadContent(game.Content);
                int mapW = _tilemap.WidthInPixels;
                int mapH = _tilemap.HeightInPixels;

                _solids = _tilemap.GetAllSolidRectangles("PlayerBorder");

                _backHomeAreas = _tilemap.GetRectangleObjects("InteractAreas", "back_home");
                _lockedAreas = _tilemap.GetRectangleObjects("InteractAreas", "locked_area");

                _gemPoints = _tilemap.GetPoints("GemSpawns", "gem");

                foreach (Vector2 p in _gemPoints)
                {
                    gems.Add(new GemSprite(p));  
                }
                foreach(var gem in gems) gem.LoadContent(game.Content);
                foreach (int i in _progress.Level1GemIndices)
                    if (i < gems.Count) gems[i].Collected = true;


                _enemyPoints = _tilemap.GetPoints("Spawns", "enemy_spawn");

                _brutePoints = _tilemap.GetPoints("Spawns", "brute_spawn");
                
                
                for (int i = 0; i < _enemyPoints.Count; i++)
                {
                    if (_progress.DeadEnemyIndices.Contains(i)) continue;   // already killed
                    enemies.Add(new EnemySprite(_enemyPoints[i])
                        { WorldSize = new Vector2(mapW, mapH), SpawnIndex = i });
                }
                foreach (var enemy in enemies) enemy.LoadContent(game.Content);

                if (!_progress.BruteDefeated)                                // don't respawn a dead brute
                {
                    foreach (Vector2 p in _brutePoints)
                        brutes.Add(new BruteSprite(p) { WorldSize = new Vector2(mapW, mapH) });
                    foreach (var brute in brutes) brute.LoadContent(game.Content);
                }

                gemsCollected = _progress.Gems;
                _hadBrutes = brutes.Count > 0 || _progress.BruteDefeated;
                _bruteDeadShown = _progress.BruteDefeated;

                _pixel = new Texture2D(game.GraphicsDevice, 1, 1);
                _pixel.SetData(new[] { Color.White });
                

                characterPlaceHolder.LoadContent(game.Content);
                characterPlaceHolder.Position = _tilemap.GetPoints("Spawns", "player_spawn")[0];
                characterPlaceHolder.WorldSize = new Vector2(mapW, mapH );

                var nav = new NavGrid(_solids, mapW, mapH, 32 / 2);
                foreach (var enemy in enemies) enemy.Nav = nav;
                foreach (var brute in brutes) brute.Nav = nav;



                // List<Vector2> orbPoints = _tilemap.GetPoints("GlowItems", "Magic Orb");
                // _relic = new GlowPickup(orbPoints[0]); 
                // _relic.LoadContent(game.Content, game.GraphicsDevice);    


                // rain = game.Content.Load<Song>("rain");
                // MediaPlayer.IsRepeating = true;
                // MediaPlayer.Volume = 0.50f; 
                // MediaPlayer.Play(rain);
            
            


        }


        public override void Deactivate()
        {

            base.Deactivate();
        }

        public override void Unload()
        {
            // MediaPlayer.Stop();
            // if (_rain != null) game.Components.Remove(_rain);
            
            
            
            
            _content.Unload();

        }

        // This method checks the GameScreen.IsActive property, so the game will
        // stop updating when the pause menu is active, or if you tab away to a different application.
        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, false);
            if (!IsActive) return;

            _hud.Update(gameTime);

            _popup.Update(gameTime);
            
            // // Gradually fade in or out depending on whether we are covered by the pause screen.
            if (coveredByOtherScreen)
                _pauseAlpha = Math.Min(_pauseAlpha + 1f / 32, 1);
            else
                _pauseAlpha = Math.Max(_pauseAlpha - 1f / 32, 0);

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            game.Exit();//COME BACK CHANGE TO OPTIONS MENU OR PAUSE MENU

            var keys = Keyboard.GetState();
            if(keys.IsKeyDown(Keys.P) && _prevKeys.IsKeyUp(Keys.P))
            {
                SaveGame();
            }
            if(keys.IsKeyDown(Keys.L) && _prevKeys.IsKeyUp(Keys.L))
            {
                LoadGame();
            }
            if(keys.IsKeyDown(Keys.K) && _prevKeys.IsKeyUp(Keys.K))
            {
                DeleteSave();
            }

            // TODO: Add your update logic here
            MouseState mouse = Mouse.GetState();
            Vector2 mouseWorld = Vector2.Transform(
                new Vector2(mouse.X, mouse.Y), Matrix.Invert(GetCameraTransform()));

            characterPlaceHolder.Update(gameTime, _solids, mouseWorld);
            characterPlaceHolder.Color = Color.White;

            bool inArea = false;
            foreach(var area in _backHomeAreas)
            {
                if (!area.CollidesWith(characterPlaceHolder.Bounds)) continue;
                inArea = true;

                    if (_hadBrutes && brutes.Count == 0)
                    {
                        
                        characterPlaceHolder.Color = Color.Green;
                        _popup.Show("Press 'E' to go back home.", 4f);
                        if(keys.IsKeyDown(Keys.E) && _prevKeys.IsKeyUp(Keys.E))
                        {
                            ReturnToLobby();
                            return;
                        }
                    }
                    else if (!_wasInArea) 
                    {
                        _popup.Show("KILL. THE. BRUTE.", 4f);
                    }
            }
            _wasInArea = inArea;



            foreach(var gem in gems)
            {
                if (!gem.Collected && gem.Bounds.CollidesWith(characterPlaceHolder.Bounds))
                {
                    characterPlaceHolder.Color = Color.Gold;
                    gem.Collected = true;
                    gemsCollected++;
                    gemPickup.Play();
                    
                }
            }


            foreach (var enemy in enemies)
            {
                enemy.PlayerCenter = characterPlaceHolder.Position + new Vector2(characterPlaceHolder.Bounds.Width    / 2f, characterPlaceHolder.Bounds.Height / 2f);
                enemy.Update(gameTime, _solids);
                if (enemy.Bounds.CollidesWith(characterPlaceHolder.Bounds))
                {
                    if (characterPlaceHolder.TakeDamage(1)) death.Play();
                }
            }

            foreach (var arrow in characterPlaceHolder.Arrows)
            {
                foreach (var enemy in enemies)
                {
                    if (arrow.IsAlive && enemy.IsAlive && arrow.Bounds.CollidesWith(enemy.Bounds))
                    {
                        arrow.Kill();
                        hitmarker.Play();
                        enemy.TakeDamage(1);
                        break;                       // one arrow, one target
                    }
                    
                }

                foreach (var brute in brutes)
                {
                    if (arrow.IsAlive && brute.IsAlive  && arrow.Bounds.CollidesWith(brute.Bounds))
                    { 
                        arrow.Kill(); 
                        hitmarker.Play();
                        brute.TakeDamage(1); 
                        break;
                    }
                }
            }

            // brutes vs player
            foreach (var brute in brutes)
            {
                brute.PlayerCenter = characterPlaceHolder.Position;   // Position is already the center
                brute.Update(gameTime, _solids);

                if (brute.Bounds.CollidesWith(characterPlaceHolder.Bounds))
                {
                    if (characterPlaceHolder.TakeDamage(1)) death.Play();
                }
            }


            // cleanup (after all loops, never inside a foreach over the list)

            foreach (var e in enemies)
                if (!e.IsAlive) _progress.DeadEnemyIndices.Add(e.SpawnIndex);
            enemies.RemoveAll(e => !e.IsAlive);
            brutes.RemoveAll(b => !b.IsAlive);
            if (_hadBrutes && !_bruteDeadShown && brutes.Count == 0)
            {
                _bruteDeadShown = true;
                _progress.BruteDefeated = true;
                if (characterPlaceHolder.IsAlive)   // don't stack on top of the death screen
                    ScreenManager.AddScreen(new VictoryScreen(), ControllingPlayer);
            }

            if (!characterPlaceHolder.IsAlive && !_deathShown)
            {
                _deathShown = true;
                ScreenManager.AddScreen(new DeathScreen(), ControllingPlayer);
            }

            _prevKeys = keys;
        }

        // Unlike the Update method, this will only be called when the gameplay screen is active.
        public override void HandleInput(GameTime gameTime, InputState input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            // Look up inputs for the active player profile.
            int playerIndex = (int)ControllingPlayer.Value;

            var keyboardState = input.CurrentKeyboardState;
            var gamePadState = input.CurrentGamePadStates[playerIndex];

            // The game pauses either if the user presses the pause button, or if
            // they unplug the active gamepad. This requires us to keep track of
            // whether a gamepad was ever plugged in, because we don't want to pause
            // on PC if they are playing with a keyboard and have no gamepad at all!
            bool gamePadDisconnected = !gamePadState.IsConnected && input.GamePadWasConnected[playerIndex];

            PlayerIndex player;
            if (_pauseAction.Occurred(input, ControllingPlayer, out player) || gamePadDisconnected)
            {

                ScreenManager.AddScreen(new PauseMenuScreen(), ControllingPlayer);

            }
            else
            {
                // Otherwise move the player position.
                var movement = Vector2.Zero;

                if (keyboardState.IsKeyDown(Keys.Left))
                    movement.X--;

                if (keyboardState.IsKeyDown(Keys.Right))
                    movement.X++;

                if (keyboardState.IsKeyDown(Keys.Up))
                    movement.Y--;

                if (keyboardState.IsKeyDown(Keys.Down))
                    movement.Y++;

                var thumbstick = gamePadState.ThumbSticks.Left;

                movement.X += thumbstick.X;
                movement.Y -= thumbstick.Y;

                

                if (movement.Length() > 1)
                    movement.Normalize();

                _playerPosition += movement * 8f;
            }
        }

        public override void Draw(GameTime gameTime)
        {
            game.GraphicsDevice.Clear(Color.CornflowerBlue);
            
            Matrix transform = GetCameraTransform();

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: transform);
            _tilemap.Draw(_spriteBatch);

            foreach (var gem in gems) gem.Draw(gameTime, _spriteBatch);

            foreach (var enemy in enemies) enemy.Draw(gameTime, _spriteBatch);

            foreach (var brute in brutes) brute.Draw(gameTime, _spriteBatch);

            characterPlaceHolder.Draw(gameTime, _spriteBatch);

            _spriteBatch.End();

            
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
                            blendState: BlendState.Additive,
                            transformMatrix: transform);

            
            _spriteBatch.End();

            _spriteBatch.Begin();
            _popup.Draw(_spriteBatch, _gameFont, _pixel, game.GraphicsDevice.Viewport);
            _spriteBatch.End();

            _hud.Draw(_spriteBatch, _gameFont, game.GraphicsDevice.Viewport,
                characterPlaceHolder.Health, characterPlaceHolder.MaxHealth, gemsCollected);

        }


        private void SaveGame()
        {
            var save = new JsonSave(characterPlaceHolder.Position, gemsCollected, gems, _gemPoints);
            save.SaveToFile();
        }

        private void LoadGame()
        {
            var save = JsonSave.LoadFromFile();
            if (save == null) return;

            characterPlaceHolder.Position = save.PlayerPosition;
            gemsCollected = save.GemsCollected;

            // Match saved gems to the ones loaded from the map by position
            foreach (var saved in save.Gems)
            {
                for (int i = 0; i < _gemPoints.Count; i++)
                {
                    if (Math.Abs(_gemPoints[i].X - saved.X) < 0.01f &&
                        Math.Abs(_gemPoints[i].Y - saved.Y) < 0.01f)
                    {
                        gems[i].Collected = saved.Collected;
                        break;
                    }
                }
            }
        }

        private void DeleteSave()
        {
            JsonSave.DeleteSave();
        }


        private Matrix GetCameraTransform()
        {
            var viewport = game.GraphicsDevice.Viewport;
            Vector2 visibleSize = new Vector2(viewport.Width, viewport.Height) / Zoom;

            Vector2 cameraPos = characterPlaceHolder.Position - visibleSize / 2f;

            float maxX = Math.Max(0, _tilemap.WidthInPixels - visibleSize.X);
            float maxY = Math.Max(0, _tilemap.HeightInPixels - visibleSize.Y);
            cameraPos = Vector2.Clamp(cameraPos, Vector2.Zero, new Vector2(maxX, maxY));

            return Matrix.CreateTranslation(-cameraPos.X, -cameraPos.Y, 0)
                * Matrix.CreateScale(Zoom, Zoom, 1f);
        }

        private void ReturnToLobby()
        {
            _progress.Gems = gemsCollected;
            _progress.Health = characterPlaceHolder.Health;
            _progress.ReturningFromLevel = true;

            _progress.Level1GemIndices.Clear();
            for (int i = 0; i < gems.Count; i++)
                if (gems[i].Collected) _progress.Level1GemIndices.Add(i);

            LoadingScreen.Load(ScreenManager, true, ControllingPlayer, new GameplayScreen(_progress));
        }


    }

    


    
}