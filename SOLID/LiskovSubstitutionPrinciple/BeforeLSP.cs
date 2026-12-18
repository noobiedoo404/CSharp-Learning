//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;

//namespace SOLID_Principle.LiskovSubstitutionPrinciple
//{
//    public class BeforeLSP
//    {
//        public class Rectangle
//        {
//            public virtual int Height { get; set; }
//            public virtual int Widht { get; set; }

//            public int Area()
//            {
//                return this.Height * this.Widht;

//            }
//        }

//        public class Circle : Rectangle
//        {
//            public override int Height
//            {
//                set
//                {
//                    // this.Height = this.Width = value ; Infinite recursion happens when a setter calls itself indefinitely.
//                    base.Height = value;
//                    base.Widht = value;
//                }
//            }

//            public override int Widht { get => base.Widht; set => base.Widht = value; }



//        }

//        public double GetRectangleArea(Rectangle rectangle)
//        {
//            var area = rectangle.Area();
//            return area == 50 ? area : 0;
//        }


//        // example 2 Bird/Penguin

//        public class Bird
//        {
//            public virtual void MakeItFly()
//            {
//                Console.WriteLine("The bird is flying!");
//            }
//        }

//        public class Penguin : Bird
//        {
//            public override void MakeItFly()
//            {
//                throw new Exception(" Penguin can't fly :)");
//            }
//        }
//    }
//}
