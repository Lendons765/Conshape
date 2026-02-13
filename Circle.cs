using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conShape
{
    internal class Circle : Shape
    {
        private double radius;

        public double Radius { get => radius; set => radius = value; }

        public Circle(string name, string color, int noSide, double radius)
        {
            base.Name = name;
            base.Color = color;
            base.NoSide = noSide;
            this.radius = radius;
        }

        public override string ToString()
        {
            return "\nName: " + base.Name +
                   "\nColor: " + base.Color +
                   "\nNo. of Side: " + base.NoSide +
                   "\nRadius: " + radius +
                   "\nArea of Circle: " + ComputeArea();
        }

        public override double ComputeArea()
        {
            return Math.PI * radius * radius;
        }
    }
}
