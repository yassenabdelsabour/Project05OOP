using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project05OOP.NewFolder
{
    internal class Rectangle : IRectangle
    {
        // Rectangle class implementing IRectangle interface
        public decimal Height { get; set; }
        public decimal Width { get; set; }
        public decimal Area
        {
            get { return Height * Width; }
        }

        decimal IShape.Area { get ; set; }

        public Rectangle(decimal height, decimal width)
        {
            Height = height;
            Width = width;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape: Rectangle\nHeight: {Height},\nWidth: {Width},\nArea: {Area}");
        }
    }
    
    
}
