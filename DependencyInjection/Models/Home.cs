using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Models
{
    public class Home : IHome
    {
        public void ProvideShelter(IPerson person)
        {
            Console.WriteLine(person + "stays at home");
        }
    }
}
