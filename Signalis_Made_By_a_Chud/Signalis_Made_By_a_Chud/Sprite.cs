using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Signalis_Made_By_a_Chud
{
    public class Sprite
    {

        public Texture2D art;
        public Texture2D deadart;

        public Vector2 position;
        public Rectangle collider;
        public Rectangle deadCollider;

        public bool dead;
       // public int hp;

        //public Random rng = new Random();

        public Sprite(Texture2D txr, Texture2D deadtxr, int xPos, int yPos)
        {

            art = txr;
            deadart = deadtxr;
            position = new Vector2(xPos, yPos);
            collider = new Rectangle(xPos, yPos, txr.Width - 4, txr.Height);
            deadCollider = new Rectangle(xPos, yPos, 0, 0);
            dead = false;
            //hp = 5;

        }
    }
}
