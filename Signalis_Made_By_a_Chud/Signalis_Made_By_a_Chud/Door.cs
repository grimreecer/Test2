
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Signalis_Made_By_a_Chud
{

    class Door
    {
        public Texture2D openArt;
        public Texture2D closedArt;

        public Vector2 position;
        public Rectangle collider;

        Random rng = new Random();

        

        // public float Speed;

        // public int score;

        public Door(Texture2D openTxr, Texture2D  closedTxr, int xPos, int yPos)
        {
            openArt = openTxr;
            closedArt = closedTxr;
            position = new Vector2(xPos, yPos);
            collider = new Rectangle(xPos, yPos, openTxr.Width, openTxr.Height);
           
        }

        public void UpdateMe()
        {

            collider.X = (int)position.X;
            collider.Y = (int)position.Y;

           

        }
        public void DrawMe(SpriteBatch sb)
        {
            sb.Draw(openArt, collider, Color.White);
        }
    }
}