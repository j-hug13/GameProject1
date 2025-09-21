using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GameProject1
{
    public class Game1 : Game
    {
        private Texture2D backgroundTexture;
        private Texture2D groundTexture;

        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private Character player;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            graphics.PreferredBackBufferWidth = 1800;
            graphics.PreferredBackBufferHeight = 1000;
            graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            backgroundTexture = Content.Load<Texture2D>("background");
            groundTexture = Content.Load<Texture2D>("ground");

            Texture2D idle = Content.Load<Texture2D>("idle");
            Texture2D run = Content.Load<Texture2D>("run");
            Texture2D jump = Content.Load<Texture2D>("jump");

            player = new Character(this, idle, run, jump);

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            player.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            Rectangle screenBounds = GraphicsDevice.Viewport.Bounds;
            spriteBatch.Draw(backgroundTexture, screenBounds, Color.White);

            spriteBatch.Draw(groundTexture, new Vector2(0, 800), Color.White);

            player.Draw(gameTime, spriteBatch);
            
            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
