using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project05OOP.NewFolder
{
   internal interface ICircle : IShape
    {
        //interface named ICircle with a property Radius and a method CalculateCircumference
        public decimal Radius { get; set; }
    }
}
