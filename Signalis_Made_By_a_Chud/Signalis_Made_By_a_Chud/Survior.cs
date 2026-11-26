using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace Signalis_Made_By_a_Chud;

public class Survivor : Sprite
{
    // could make survivor the infected and the longer you take the more infected you become
    public bool direction;
    
    public Survivor(Texture2D txr, Texture2D deadtxr, int xPos, int yPos) : base(txr, deadtxr, xPos,  yPos)
    {

        #region neanderthal way that didnt use inheritance
        //art = txr;

        //position =  new Vector2 (xPos, yPos);

        //collider = new Rectangle (xPos, yPos, art.Width, art.Height);
        //Collider = new Rectangle(0, 0, 0, 0); if dead
        #endregion
        direction = false;
        //false is right
   
    }

    public void UpdateMe(KeyboardState kb)
    {
        collider.Y = (int)position.Y;
        collider.X = (int)position.X;

        #region Controller
        if (kb.IsKeyDown(Keys.W) && position.Y > 100)
        {
            // move up
            position.Y -= 4;
            
        }

        if (kb.IsKeyDown(Keys.S) && position.Y < 720 - art.Height)
        {
            // move down
            position.Y += 4;
        }



        if (kb.IsKeyDown(Keys.A) && position.X > 0)
        {
            // move left
            position.X -= 4;
            direction = true;
            Debug.WriteLine(position.X);
        }

        if (kb.IsKeyDown(Keys.D) && position.X < 1080 - art.Width)
        {
            // move right
            position.X += 4;
            direction = false;
        }
        #endregion

    }

    public void DrawMe(SpriteBatch sb, MouseState ms)
    {
        if (dead == false)
        {
            if (direction == true)
            {
                sb.Draw(art, collider, Color.White);
            }
            else
            {    
                sb.Draw(art, collider, null, Color.White, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 0f);
            }
        }
        else
        {
            //sb.Draw(art, new Rectangle(0,0,0,0), Color.White);
            sb.Draw(deadart, collider, Color.White);
            
        }
    }
}
#region Pandoras box (unused/ obsolete code)

//foreach (TheArisen a in enemies)
//{
//    if (a.alive == true && surv.collider.Intersects(a.collider))
//    {    
//        surv.dead = true;
//    }
//}


//public class Bullet
//{
//    public Texture2D art;

//    public Vector2 position;
//    public Rectangle collider;

//    public float speed;

//    //Random rng = new Random();

//    // public float Speed;

//    // public int score;

//    public Bullet(Texture2D txr, int xPos, int yPos)
//    {
//        art = txr;
//        position = new Vector2(xPos, yPos);
//        collider = new Rectangle(xPos, yPos, txr.Width, txr.Height);

//        speed = 10f;

//    }

//    public void UpdateMe()
//    {

//        collider.X = (int)position.X;

//        collider.Y = (int)position.Y;



//    }
//    public void DrawMe(SpriteBatch sb)
//    {

//        sb.Draw(art, collider, Color.White);


//    }
//}
#endregion