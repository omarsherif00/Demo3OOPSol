using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo3OOP.inheritance
{

    //X,Y
    //MyFunc()
    //Product()
    //ToString()
    internal class Child:Parent
    {
        #region prperties
        public int Z { get; set; }

        #endregion

        //so by default constructo of child chains the parent empty paramterless constructor
        #region constructor

        //public Child(int x, int y, int z)
        //{
        //    X = x;
        //    Y = y;
        //    Z = z;
        //}

        public Child(int x,int y,int z):base(x,y)
        {
            Z = z;
        }

        #endregion

        #region methods
        public override string ToString()
        {
            return $"X:{X} , Y:{Y} , Z:{Z}";
        }

        public override int Product()
        {
            return base.Product()*Z;
            //return X*Y*Z;
        }

        public new void MyFunc()
        {
            Console.WriteLine("im a child");
        }

        #endregion
    }
}
