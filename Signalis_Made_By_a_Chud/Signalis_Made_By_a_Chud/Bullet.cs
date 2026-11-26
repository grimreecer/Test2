

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Signalis_Made_By_a_Chud
{

    using Microsoft.Xna.Framework.Graphics;
    using Microsoft.Xna.Framework.Input;

    public class Bullet : Sprite
    {
  
        public float speed;
        Survivor surv;

        public Bullet(Texture2D txr, Texture2D deadtxr, int xPos, int yPos, Survivor surv) : base(txr, deadtxr, xPos, yPos)
        {
     
            speed = 10f;
            this.surv = surv;

        }

        public void UpdateMe(KeyboardState kb, MouseState m)
        {

            collider.X = (int)position.X;
            collider.Y = (int)position.Y;

            position.X = m.Position.X;
            position.Y = m.Position.Y;
        }
        public void DrawMe(SpriteBatch sb, KeyboardState kb, MouseState m)
        { 
            #region bullet spawn
            //if (kb.IsKeyDown(Keys.F))
            //{
            //    sb.Draw(art, collider, Color.White);
            //}
            //else
            //{
            //    position.X = (int)surv.position.X;
            //    position.Y = (int)surv.position.Y;
            //    //collider = new Rectangle(0, 0, 0, 0);
            //}
            #endregion
            sb.Draw(art, collider, Color.White);
        }
    }
}