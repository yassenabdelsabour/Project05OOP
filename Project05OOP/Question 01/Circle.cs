using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project05OOP.NewFolder
{
    internal class Circle : ICircle
    {
        // Circle class implementing ICircle interface
        public decimal Radius { get; set; }
        decimal IShape.Area { get; set; }
        public decimal Area
        {
            get { return (decimal) Math.PI * Radius * Radius; }
          
        }

        

        public Circle(decimal radius)
        {
            Radius = radius;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape:Circle \nRadius: {Radius},\nArea: {Area}");
        }
    }
    
    
}
