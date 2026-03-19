using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAndDevelopPP6
{
    internal struct Point
    {
        public int x;
        public int y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public void Move(int deltaX, int deltaY)
        {
            x += deltaX;
            y += deltaY;
        }

        public string PrintCoordinates()
        {
            return $"Точка: ({x}, {y})";
        }
    }
}
