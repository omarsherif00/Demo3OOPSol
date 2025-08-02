using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeB:TypeA
    {

        public TypeB()
        {
           // A = 1; //invalid - not inherited => [private]
            B = 2; //valid - inherited => [internal]
            C = 3; //valid - inherited => [public]
            X = 4; //valid - inherited => [private protected] =>[private]
            Y = 5; //valid - inherited => [protected] => [private]
            Z = 6; //valid - inherited => [protected internal] => [internal]

        }

        //public void AccessTypeA() {
        //    TypeA typeAObj = new TypeA();
        //    //typeAObj.A = 1; //invalid [private] accessed only within its scope
        //    typeAObj.B = 2; //valid [internal] accessed within its scope and outside the scope [same project]
        //    typeAObj.C = 3; //valid [public] accessed within its scope and outside the scope [same project /different project]
        //    //typeAObj.X = 4; //invalid [private protected]=>[private] accessed only within its scope
        //    //typeAObj.Y = 5;  //invalid [protected]=>[private] accessed only within its scope
        //    typeAObj.Z = 6; //valid [internal protected]=>[internal] accessed within its scope and outside the scope [same project]

        //}
    }
}
