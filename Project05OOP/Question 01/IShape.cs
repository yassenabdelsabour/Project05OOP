using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project05OOP.NewFolder
{
    internal interface IShape
    {
        //interface named IShape with a property Area and a method DisplayShapeInfo
        public decimal Area { get; set; }
        public void DisplayShapeInfo();
    }
}
