using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conShape
{
    internal class Rectangle : Shape
    {
        private double length;
        private double width;

        public double Length { get => length; set => length = value; }
        public double Width { get => width; set => width = value; }
        public Rectangle(string name, string color, int noSide, double length, double width)
        {
            base.Name = name;
            base.Color = color;
            base.NoSide = noSide;
            this.length = length;
            this.width = width;


        }
        public override string ToString()
        {
            return "\nName: " + base.Name +
                "\nColor: " + base.Color +
                "\nNo. of Side: " + base.NoSide +
                "\nNo . of Length: " + this.length +
                "\nNo. of Width: " + this.width +
                "\nNo. of Area: " + this.ComputeArea();
        }

        public override double ComputeArea()
        {
            return length * width;

        }
    }
}
