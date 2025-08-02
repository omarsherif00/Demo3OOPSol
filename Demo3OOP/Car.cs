using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo3OOP
{
    internal class Car
    {
        #region Attributes
        private int id;//4 byte
        private string? model;//4 byte
        private double speed;//8 byte

      
        #endregion

        #region properties
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string? Model
        {
            get { return model; }
            set { model = value; }


        }

        public double Speed
        {
            get { return speed; }
            set { speed = value; }
        }
        #endregion

        #region constructor

        //once ypu create user difined constructor 
        //compiler will no longer generate paramaterless constructor

        //unlike struct
        //compiler will always generate paramaterless constructor [default] even if you create user defined one

        //overloading : different signature ,same body ,differen behaviour
        public Car(int id, string? model, double speed)//3 parameters
        {
            this.id = id;
            this.model = model;
            this.speed = speed;
            Console.WriteLine("first constructor");
        }


        //avoid code duplication [behaviour]
        public Car(int id, string? model):this(id,model,250)//2 paramters
        {
            //this.id = id;
            //this.model = model;
            //speed = 250;
            Console.WriteLine("seconed constructor");
        }

        public Car(int id):this(id,"audi")
        {
            //this.id = id;
            //model="audi";
            //speed = 250;
            Console.WriteLine("third constructor");
        }






        #endregion

        #region methods
        public override string ToString()
        {
            return $"ID:{id}\nModel{model}\nSpeed:{speed}";
        }
        #endregion



    }
}
