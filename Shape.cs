using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conShape
{
    internal class Shape
    {
        private string name;
        private string color;
        private int noSide;

        public Shape() { }

        public Shape(string name, string color, int noSide)
        {
            this.name = name;
            this.color = color;
            this.noSide = noSide;
        }

        public string Name { get => name; set => name = value; }
        public string Color { get => color; set => color = value; }
        public int NoSide { get => noSide; set => noSide = value; }


        public override string ToString()
        {
            return "\nName: " + this.Name +
                "\nColor:" + this.color +
                "\nNo. of Side:" + this.noSide +
                "\nArea of a Shape: " + this.ComputeArea();

        }

        public virtual double ComputeArea()
        {
            return 0.0;
        }

    }
}
