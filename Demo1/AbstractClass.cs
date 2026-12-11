using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo1
{
    public  class AbstractClass
    {
        public int IdProd;
        public double CurrentSize;
        public int CurrentQuantity;
        public AbstractClass(int id, double currentsize, int currentquantity)
        { 
            IdProd = id;
            CurrentSize = currentsize;
            CurrentQuantity = currentquantity;
        }
    }
}
