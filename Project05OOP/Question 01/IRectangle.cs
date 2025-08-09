using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project05OOP.NewFolder
{
    internal interface IRectangle : IShape
    {
        //interface named IRectangle with properties Height and Width
        public decimal Height { get; set; }
        public decimal Width { get; set; }

    }
}
