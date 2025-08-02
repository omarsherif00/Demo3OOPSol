using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo3OOP.inheritance
{
    internal class Parent
    {

        #region properties
        public int X { get; set; }
        public int Y { get; set; }

        #endregion

        #region constructor

        public Parent(int x, int y)
        {
            X = x;
            Y = y;
        }

        #endregion


        #region methods
        public virtual int Product()
        {
            return X*Y;
        }

        public override string ToString()
        {
            return $"X:{X} , Y:{Y}";
        }

        public void MyFunc()
        {
            Console.WriteLine("im the parent");
        }
        #endregion
    }
}
