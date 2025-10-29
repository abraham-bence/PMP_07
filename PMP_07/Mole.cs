using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMP_07
{
    internal class Mole
    {
        private int posX;
        private int posY;

        public Mole(int posX, int posY)
        {
            this.posX = posX;
            this.posY = posY;
        }

        public void Hide(int x, int y)
        {
            Random rnd = new Random();

            Console.Clear();

            this.posX = rnd.Next(0, x);
            this.posY = rnd.Next(0, y);
            
        }

        public void TurnUp()
        {
            Console.CursorTop = posY;
            Console.CursorLeft = posX;
            Console.WriteLine("M");
        }

        public int getX() { return posX; }
        public int getY() { return posY; }
    }
}
