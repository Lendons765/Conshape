using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conShape
{
    internal class Square : Shape
    {
        private double sideLength;
        public double SideLength { get => sideLength; set => sideLength = value; }
        public Square(string name, string color, int noSide, double sideLength)
        {
            base.Name = name;
            base.Color = color;
            base.NoSide = noSide;
            this.SideLength = sideLength;
        }

        public override string ToString()
        {
            return "\nName: " + base.Name +
                "\nColor: " + base.Color +
                "\nNo . of side: " + base.NoSide +
                "\nLength of Area: " + this.sideLength +
                "\nArea of a Square: " + this.ComputeArea();


        }

        public override double ComputeArea()
        {
            return Math.Pow(sideLength, 2);
        }
    }
}
