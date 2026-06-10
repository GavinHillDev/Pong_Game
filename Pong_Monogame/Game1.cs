using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
namespace Pong_Monogame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private int speed = 5;
        private Texture2D _CharacterOne;
        private Rectangle _CharacterPos = new Rectangle(0, 0, 50, 100);
        private Rectangle _screenBorders;

        private Rectangle _BallPos = new Rectangle(0, 0, 5, 5);

        private Texture2D _Ball;
        private Vector2 _BallVelocity;
        private Rectangle _AiCharacterPos = new Rectangle(0, 0, 50, 100);

        private Rectangle _AiCharacterBorder;

        private int _PlayerScore;
        private int _AiScore;

        SpriteFont _Font;
        Vector2 _FontPos;


        private bool _deadBall;

        private Texture2D _AiCharacter;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _screenBorders = new Rectangle(0, 0, GraphicsDevice.PresentationParameters.BackBufferWidth, GraphicsDevice.PresentationParameters.BackBufferHeight);
            _AiCharacterPos.X = _screenBorders.Right - _CharacterPos.Width;
            _AiCharacterPos.Y = _screenBorders.Top;
            _deadBall = true;
            _BallPos.X = _screenBorders.Right / 2;
            _BallPos.Y = _screenBorders.Bottom / 2;
            _AiCharacterBorder = new Rectangle(0, 0, _AiCharacterPos.Width, _AiCharacterPos.Height * 2);
           
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _CharacterOne = new Texture2D(GraphicsDevice, 1, 1);
            _CharacterOne.SetData(new[] { Color.White });

            _AiCharacter = new Texture2D(GraphicsDevice, 1, 1);
            _AiCharacter.SetData(new[] { Color.White });

            _Ball = new Texture2D(GraphicsDevice, 1, 1);
            _Ball.SetData(new[] { Color.White });


            //Font, comes from Mgcb
            _Font = Content.Load<SpriteFont>("MyMenuFont");
            Viewport viewport= _graphics.GraphicsDevice.Viewport;

            _FontPos = new Vector2(viewport.Width / 2, (viewport.Height - viewport.Height) + 15);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            CheckKeyBoardInput();
            if (_deadBall && Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                
                _deadBall = false;
                ballMovement();

            }
           _screenBorders = new Rectangle(0, 0, GraphicsDevice.PresentationParameters.BackBufferWidth, GraphicsDevice.PresentationParameters.BackBufferHeight);
            if (_deadBall)
            {
                respawnBall();
            }

            Vector2 newPos = new Vector2(_BallPos.X, _BallPos.Y) + _BallVelocity;

            Vector2 normal = Vector2.Zero;



            if (_BallPos.X < _screenBorders.Left)
            {
                _deadBall = true;
                _AiScore += 1;
            }
            else if (_BallPos.X > _screenBorders.Right)
            {
                _deadBall = true;
                _PlayerScore += 1;
            }
            if (_BallPos.Y < _screenBorders.Top)
            {
                normal.Y = Vector2.UnitY.Y;
                newPos.Y = _screenBorders.Top + (_Ball.Height / 2);
            }
            else if (_BallPos.Y > _screenBorders.Bottom)
            {
                normal.Y = -Vector2.UnitY.Y;
                newPos.Y = _screenBorders.Bottom - (_Ball.Height * 2);

            }
            if (_CharacterPos.Y < _screenBorders.Top)
            {
                _CharacterPos.Y = _screenBorders.Top;
            }
            if (_CharacterPos.Y + _CharacterPos.Height  > _screenBorders.Bottom)
            {
                _CharacterPos.Y = _screenBorders.Bottom - _CharacterPos.Height ;
            }
            if (_BallPos.Intersects(_CharacterPos))
            {
                normal.X = -Vector2.UnitX.X;
                newPos.X = _CharacterPos.Right + (_Ball.Width * 2);

                Debug.Print(_BallPos.X.ToString());

                normal.Normalize();
                _BallVelocity = Vector2.Reflect(_BallVelocity, new Vector2(0,0));
            }

            if (_BallPos.Intersects(_AiCharacterPos))
            {
                normal.X = -Vector2.UnitX.X;
                newPos.X = _AiCharacterPos.Left - (_Ball.Width * 6);

                Debug.Print(_BallPos.X.ToString());

                normal.Normalize();
                _BallVelocity = Vector2.Reflect(_BallVelocity, new Vector2(0, 0));
                

            }

            if (normal != Vector2.Zero)
            {
                normal.Normalize();
                _BallVelocity = Vector2.Reflect(_BallVelocity, normal);
            }

            _BallPos.X = (int)newPos.X;
            _BallPos.Y = (int)newPos.Y;

            if (_BallPos.Y > (_screenBorders.Height / 2) && !(_BallPos.Y > _screenBorders.Bottom - 50))
            {
                _AiCharacterPos.Y = (int)newPos.Y - 50 + _BallPos.Height;
            }
            else if (_BallPos.Y < (_screenBorders.Height / 2) && !(_BallPos.Y < 50))
            {
                _AiCharacterPos.Y = (int)newPos.Y - 50 - _BallPos.Height;
            }
                base.Update(gameTime);
        }
        private void respawnBall()
        {
            _BallVelocity = new Vector2(0, 0);
            _BallPos.X = _screenBorders.Right / 2;
            _BallPos.Y = _screenBorders.Bottom / 2;
             
            }
          
        
        private void ballMovement()
        {
            float angle = (float)(Random.Shared.NextDouble() * Math.PI * 3);
            float x = (float)Math.Cos(angle);
            float y = (float)Math.Sin(angle);
            Vector2 direction = new Vector2(x, y);
            if (direction.X == 0)
            {
                ballMovement();
            }
            else
            {
                _BallVelocity = direction * speed;
            }
                 
        }
       
        private void CheckKeyBoardInput()
        {
            if (Keyboard.GetState().IsKeyDown(Keys.W))
            {
                _CharacterPos.Y -= speed;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                _CharacterPos.Y += speed;
            }
            //Testing Purposes
            //if (Keyboard.GetState().IsKeyDown(Keys.D))
            //{
            //    _CharacterPos.X += speed;
            //}
            //if (Keyboard.GetState().IsKeyDown(Keys.A))
            //{
            //    _CharacterPos.X -= speed;
            //}

        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            _spriteBatch.Draw(_CharacterOne, _CharacterPos, Color.Pink);
            _spriteBatch.Draw(_AiCharacter, _AiCharacterPos, Color.Red);
            _spriteBatch.Draw(_Ball, _BallPos, Color.Black);

            //Font Text
            string output = $"Player Score:{_PlayerScore} | Ai Score:{_AiScore}";
            Vector2 FontOrigin = _Font.MeasureString(output) / 2;
            _spriteBatch.DrawString(_Font, output, _FontPos, Color.BlueViolet, 0, FontOrigin, 1.0f, SpriteEffects.None, 0.5f);
            _spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
       
    }
}
