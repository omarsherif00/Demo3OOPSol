using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;

namespace Demo3OOP.inheritance
{
    internal class TypeD:TypeA
    {
        public TypeD()
        {
            // A = 1; //invalid - not inherited => [private]
            // B = 2; //invalid - not inherited => [internal]
            C = 3; //valid - inherited => [public]
           // X = 4; //invalid - not inherited => [private protected] =>[private]
            Y = 5; //valid - inherited => [protected] => [private]
            Z = 6; //valid - inherited => [protected internal] => [internal]

        }
    }
}
