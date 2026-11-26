using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Signalis_Made_By_a_Chud
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        
        //public static Rectangle screenbounds = new Rectangle(new Point(1617), new Point(747));
        List<TheChanged> enemies = [];
        public List<Bullet> bullets = [];


        KeyboardState kb;
        MouseState m;

        Survivor surv;
        Bullet bullet;
        Texture2D background;
        Door door;
        Grenade grenade;

        public static Random rng = new Random();
        //game1.rng is usable

        SpriteFont font;

        bool levelSwap;

        int theHorde;
        int time;
        int bulletTime;
        
        // remember to add debug menu like in the christmas game 

        public enum Room
        {
            startroom = 0,
            level1,
            level2,
            credits
        }
        
        Room CurrentState = Room.startroom;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            _graphics.PreferredBackBufferHeight = 720;
            _graphics.PreferredBackBufferWidth = 1080;
            _graphics.ApplyChanges();

            levelSwap  = false;
            time = 0;
            bulletTime = 0;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _spriteBatch.Begin();

            surv = new Survivor(Content.Load<Texture2D>("replika"), Content.Load<Texture2D>("bullet"), 400, 400);
            //grenade = new Grenade(Content.Load<Texture2D>("grenade"), Content.Load<Texture2D>("boom"), 400, 400, surv);
            background = (Content.Load<Texture2D>("anythingbutthis"));
            door = new Door(Content.Load<Texture2D>("DoorUnlocked - Copy"), Content.Load<Texture2D>("DoorUnlocked - Copy"), 1000, 300);
            font = (Content.Load<SpriteFont>("File"));

            //make multiple sprites like in kirby for different weapons
            //maybe dont make enemies come from all directions but only left to right but keep different rooms that you use to progress
            
            _spriteBatch.End();
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            kb = Keyboard.GetState();
            m = Mouse.GetState();

            time += 1;
            bulletTime += 1;


            surv.UpdateMe(kb);
            door.UpdateMe();

            foreach (TheChanged a in enemies)
            {
                a.UpdateMe();
            }

            foreach (Bullet b in bullets)
            {
                 b.UpdateMe(kb, m);      
                // may need to add keyboard state again
            }

            #region ListAdders
            if (kb.IsKeyDown(Keys.F) && bulletTime >= 6)
            {
                bullets.Add(new Bullet(Content.Load<Texture2D>("bullet"), Content.Load<Texture2D>("bullet"), (int)surv.position.X + rng.Next(1, 20), (int)surv.position.Y + rng.Next(1, 20), surv));
                bulletTime = 0;
            }

            if(theHorde < 3)
            {
                enemies.Add(new TheChanged(Content.Load<Texture2D>("enemy"), Content.Load<Texture2D>("enemy"), rng.Next(0, 100), rng.Next(1, 200), surv, bullet));
                theHorde += 1;
            }
            #endregion

            #region foreach loops

            foreach (TheChanged a in enemies)
            {
                if (surv.collider.Intersects(door.collider) && levelSwap == true)

                //and an if that says if the survivor intersects the door respawn somewhere random 
                {
                    a.dead = false;
                    a.position.X = rng.Next(50, 200);
                    a.position.Y = rng.Next(10, 200);
                    //break;

                }
            }

            foreach (TheChanged a in enemies)
            {
                foreach (Bullet b in bullets)
                {
                    if (a.hit == true)
                    {
                        bullets.Remove(b);
                        a.hit = false;
                        a.hp -= 1;
                        //a.alive = false;
                        break;
                    }
                }
            }

            foreach (TheChanged a in enemies)
            {
                if (a.hp <= 0)
                {
                    enemies.Remove(a);
                    theHorde -= 1;
                    //a.dead = true;
                    break;
                }
            }

            foreach (Bullet b in bullets)
            {
                foreach (TheChanged a in enemies)
                {
                    if (b.collider.Intersects(a.collider))
                    {
                        //a.alive = false;
                        a.hit = true;
                        b.dead = true;            
                        break;

                    }
                }
            }

            #endregion

            if (bullets.Count > 5)
            {
                bullets.Remove(bullets[1]);
            }

            if (surv.collider.Intersects(door.collider) && time == 30 && theHorde == 0)
            {
                levelSwap = true;
                time = 0;
                theHorde = 3;
            }

            #region Enum stuff
            switch (CurrentState)
            {

                    case Room.startroom:
                        if (levelSwap == true)
                            CurrentState = Room.level1;
                        levelSwap = false;

                        ;

                        break;

                    case Room.level1:
                        if (levelSwap == true)
                            CurrentState = Room.level2;
                        levelSwap = false;
                        break;

                    case Room.level2:
                        if (levelSwap == true)
                            CurrentState = Room.credits;
                        //add totals kills and stuff
                        levelSwap = false;
                        break;
            }

            #endregion

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();

            #region roomDraw
            if (CurrentState == Room.startroom )
            {
                _spriteBatch.Draw(background, Vector2.Zero, Color.White);
                 
            }
            else if (CurrentState == Room.level1)
            {
                _spriteBatch.Draw(background, Vector2.Zero, Color.Green);
            }
            else if (CurrentState == Room.level2)
            {
                _spriteBatch.Draw(background, Vector2.Zero, Color.Red);
            }
            else if (CurrentState == Room.credits)
            {
                _spriteBatch.DrawString(font, "Credits", new Vector2(160, 120), Color.White);
                _spriteBatch.DrawString(font, "Reece, Everything", new Vector2(160f), Color.White);
            }
            #endregion

            surv.DrawMe(_spriteBatch, m);
            //bullet.DrawMe(_spriteBatch, kb);

            foreach (TheChanged a in enemies)
            {              
                    a.DrawMe(_spriteBatch);               
            }
           
            if(enemies.Count <= 0) 
            {
                _spriteBatch.DrawString(font, "You Win Yippeeeee", new Vector2(10f), Color.White);
                door.DrawMe(_spriteBatch);
            }

            foreach (Bullet b in bullets)
            {
                b.DrawMe(_spriteBatch, kb, m);
                // may need to add keyboard state again
            }


            #region bullet spawn(the bad way)
            //if (kb.IsKeyDown(Keys.F))
            //{
            //    bullet.DrawMe(_spriteBatch, kb);
            //}
            //else
            //{
            //    bullet.position.X = (int)surv.position.X;
            //    bullet.position.Y = (int)surv.position.Y;
            //    //bullet.collider = new Rectangle(0, 0, 0, 0);
            //}
            #endregion

            #region Debug

            if (kb.IsKeyDown(Keys.O))
            {
                _spriteBatch.DrawString(font, "Resoultion" + 720 + "x" + 1080, Vector2.Zero, Color.White);
                Debug.WriteLine(door.position);
                Debug.WriteLine(time);
                Debug.WriteLine(levelSwap);
            }
            #endregion

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
