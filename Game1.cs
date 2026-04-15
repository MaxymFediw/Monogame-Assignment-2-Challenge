using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.ComponentModel;

namespace Monogame_Assignment_2_Challenge
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D rectangleTexture, circleTexture, lilGuyTexture;

        Rectangle rect1, circle1, circle2, star, ring;

        Rectangle Window;

        SpriteFont textFont;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            Window = new Rectangle(0, 0, 600, 600);

            _graphics.PreferredBackBufferWidth = Window.Width;
            _graphics.PreferredBackBufferHeight = Window.Height;
            _graphics.ApplyChanges();

                                  // X, Y
            circle2 = new Rectangle(55, 75, 382, 382);

            circle1 = new Rectangle(100, 100, 450, 450);

            star = new Rectangle(87, 50, 60, 60);

            ring = new Rectangle(75, 78, 85, 8);
            
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            
            rectangleTexture = Content.Load<Texture2D>("rectangle");

            circleTexture = Content.Load<Texture2D>("circle");

            lilGuyTexture = Content.Load<Texture2D>("lilGuy");

            textFont = Content.Load<SpriteFont>("TextFont");

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            _spriteBatch.Draw(rectangleTexture, rect1, Color.Orange);

            _spriteBatch.Draw(circleTexture, circle1, Color.Gray);

            _spriteBatch.Draw(circleTexture, circle2, Color.Black);

            _spriteBatch. Draw(circleTexture, star, Color.Orange);

            _spriteBatch.Draw(lilGuyTexture, new Vector2(250, 300), Color.White);

            _spriteBatch.Draw(circleTexture, ring, Color.Brown);

            _spriteBatch.DrawString(textFont, "Dream To The Moon!", new Vector2(58, 520), Color.Lime);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
