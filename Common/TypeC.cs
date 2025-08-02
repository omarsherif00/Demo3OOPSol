using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeC:TypeB
    {
        public void TestAccessTypeB()
        {
            TypeB typeBobj = new TypeB();
            typeBobj.B = 2;//valid [internal] accessed within its scope and outside the scope [same project]
            typeBobj.C = 3; //valid [public] accessed within its scope and outside the scope [same project /different project]
           // typeBobj.X = 4; //invalid [private protected]=>[private] accessed only within its scope
           // typeBobj.Y = 5;  //invalid [protected]=>[private] accessed only within its scope
            typeBobj.Z = 6; //valid [internal protected]=>[internal] accessed within its scope and outside the scope [same project] 
          
        }
    }
}
