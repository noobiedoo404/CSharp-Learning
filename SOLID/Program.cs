using SOLID_Principle.LiskovSubstitutionPrinciple;
using System.Net;
using static SOLID_Principle.LiskovSubstitutionPrinciple.AfterLSP;
//using static SOLID_Principle.LiskovSubstitutionPrinciple.BeforeLSP;

namespace SOLID_Principle
{
    public class Program
    {
        public static double GetArea(Shape shape)
        {
            return shape.Area();
        }

        //static void MakeBirdFly(Bird bird)
        //{
        //    bird.MakeItFly();
        //}
        static void Main(string[] args)
        {
            //// LSP : Liscov Substitution Principle
            //// Before LSP
            //var circle = new LiskovSubstitutionPrinciple.BeforeLSP.Circle();
            //circle.Height = 10;
            //Console.WriteLine(circle.Area());

            //// After LSP
            //var circle2 = new LiskovSubstitutionPrinciple.AfterLSP.Circle();
            //circle2.radius = 10;
            //Console.WriteLine(circle2.Area());

            //var rectangle = new SOLID_Principle.LiskovSubstitutionPrinciple.AfterLSP.Rectangle();
            //rectangle.Height = 10;
            //rectangle.Widht = 5;

            //Console.WriteLine(GetArea(rectangle));
            //Console.WriteLine(GetArea(circle2));


            //BeforeLSP beforeLSP = new BeforeLSP();
            //var rectangle2 = new LiskovSubstitutionPrinciple.BeforeLSP.Rectangle();
            //rectangle2.Height = 10;
            //rectangle2.Widht = 5;
            //Console.WriteLine(beforeLSP.GetRectangleArea(rectangle2));

            //LiskovSubstitutionPrinciple.BeforeLSP.Rectangle rectangle3 = new LiskovSubstitutionPrinciple.BeforeLSP.Circle();
            //rectangle2.Height = 10;
            //rectangle2.Widht = 10;
            //Console.WriteLine(beforeLSP.GetRectangleArea(rectangle3));


            // Bird/Penguin Example

            Eagle eagle = new Eagle();
            Penguin penguin = new Penguin();

            //MakeBirdFly(bird);
            eagle.Fly();
            penguin.Swim();





        }
    }
}