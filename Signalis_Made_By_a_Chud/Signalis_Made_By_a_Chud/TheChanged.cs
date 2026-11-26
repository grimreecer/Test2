
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Signalis_Made_By_a_Chud
{

    public class TheChanged : Sprite
    {
    
        Bullet bullet;
        Survivor surv;
        public bool hit;
        public int hp;

        // Constructor
        public TheChanged(Texture2D txr, Texture2D deadtxr, int xPos, int yPos, Survivor surv, Bullet bullet) : base(txr, deadtxr, xPos, yPos)
        {
           
            this.surv = surv;
            this.bullet = bullet;
            hit = false;
            hp = 1;

        }

        // Update
        public void UpdateMe()
        {

            collider.X = (int)position.X;
            
            collider.Y = (int)position.Y;

            #region infinte if statments for tracking (try figure out how to move it into enemy class)
          
            if (position.X > surv.position.X)
            {
                    position.X -= 1;
            }

            if (position.X < surv.position.X)
            {
                position.X += 1;
            }

            if (position.Y > surv.position.Y)
            {
                position.Y -= 1;
            }

            if (position.Y < surv.position.Y)
            {
                position.Y += 1;
            }
            #endregion

            if (dead == false && surv.collider.Intersects(collider))
            {
                surv.dead = true;
            }
            
        }
        public void DrawMe(SpriteBatch sb)
        {
            if (dead == false)
            {
                sb.Draw(art, collider, Color.White);
            }
            else
            {
                sb.Draw(deadart, deadCollider, Color.White);
            }
        }
    }
}