using System.ComponentModel.DataAnnotations;
using Common;
using Demo3OOP.inheritance;

namespace Demo3OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Class
            //Car c1;
            ////declare for special variable [reference] from type name "car"
            ////c1 is referencce refering to NULL [default value]
            ////this refernce can refer to object or instance from type "care" or any type inherit from car
            ////clr will allocate "4 bytes" at stack for reference "c1"



            //c1 = new Car(1, "BMW", 260);
            ////create object |inherit from class "car"
            ////1-allocate required number of bytes in heap "16" bytes
            ////2-intialize allocated bytes with default value for each datatype [id=0,model=null,speed=0]
            ////3-call user defined constructor if exists
            ////4-assign address of allocated object in heap to reference "c1"

            //Console.WriteLine(c1); 
            #endregion

            #region constructor overloading
            //Car c1 = new Car(10);
            //Console.WriteLine(c1);
            //Car c2 = new Car(20,"BYD");
            //Console.WriteLine(c2);
            //Car c3 = new Car(30,"BMW",270);
            //Console.WriteLine(c3);
            #endregion


            #region inheritance
            //Parent parentObj = new Parent(1,2);
            //parentObj.X = 10;
            //parentObj.Y = 20;
            //Console.WriteLine(parentObj);
            //int result = parentObj.Product();//object member method
            //parentObj.MyFunc();

            //Child childObj=new Child(1,2,3);
            //childObj.X = 10;
            //childObj.Y = 20;
            //childObj.Z = 30;
            //Console.WriteLine(childObj);
            //Console.WriteLine(childObj.Product());
            //childObj.MyFunc();
            #endregion

            #region Access modifier

            // TypeA typeAobj=new TypeA();
           // typeAobj.A = 1; //invalid [private] accessed only within its scope
           // typeAobj.B = 2; //valid [internal] accessed within its scope and outside the scope [same project]
           // typeAobj.X = 4; //invalid [private protected]=>[private] accessed only within its scope
           // typeAobj.C = 3; //valid accessible
            // typeAobj.Y = 5;  //invalid [protected]=>[private] accessed only within its scope
            // typeAobj.Z = 6; //valid [internal protected]=>[internal] accessed within its scope and outside the scope [same project]

            #endregion

        }
    }
}
