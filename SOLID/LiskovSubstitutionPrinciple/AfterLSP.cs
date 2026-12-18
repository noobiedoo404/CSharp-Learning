using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principle.LiskovSubstitutionPrinciple
{
    public class AfterLSP
    {
        public abstract class Shape
        {
            public abstract double Area();
        }
        public class Rectangle : Shape
        {
            public double Height { get; set; }
            public double Widht { get; set; }

            public override double Area()
            {
                return this.Height * this.Widht;

            }
        }

        public class Circle : Shape
        {
            double pi = 3.14;
            public double radius { get; set; }

            public override double Area()
            {
                return Math.PI * radius* radius;
            }



        }


        // example Bird/Penguin
        public abstract class Bird { }

        public abstract class FlyingBird: Bird
        {
            public abstract void Fly();
        }
        
        public class Eagle : FlyingBird
        {
            public override void Fly()
            {
                Console.WriteLine("Eagle can fly!");
            }
        }

        public class Penguin : Bird
        {
            public void Swim()
            {
                Console.WriteLine("Penguin can swim!");
            }
        }
    }
}
