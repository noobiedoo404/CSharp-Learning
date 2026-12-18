using Autofac;
using DependencyInjection.Models;

namespace DependencyInjection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //Person person = new Person(new Home());
            //person.TakeRefuge();
            //person.school = new School();
            //person.Study();
            //person.GetTreatment(new Hospital());

            // Step 1: Create a container builder
            var builder = new ContainerBuilder();

            // Step 2: Register types (services)
            builder.RegisterType<Person>().As<IPerson>();
            builder.RegisterType<Home>().As<IHome>();
            builder.RegisterType<School>().As<IEducationalInstitute>();
            builder.RegisterType<Hospital>().As<IHospital>();

            // Step 3: Build the container
            var container = builder.Build();

            // Step 4: Resolve the dependencies and use the service
            using (var scope = container.BeginLifetimeScope())
            {
                var person = scope.Resolve<IPerson>();
                person.TakeRefuge();
                var school = scope.Resolve<IEducationalInstitute>();
                person.school = school;
                person.Study();
                person.GetTreatment(scope.Resolve<IHospital>());
                
            }

        }
    }
}