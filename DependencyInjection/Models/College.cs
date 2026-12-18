using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Models
{
    public class Collage : IEducationalInstitute
    {
        public void ProvideEducation(Person person)
        {
            Console.WriteLine("Educate person in college");
        }
    }
}
