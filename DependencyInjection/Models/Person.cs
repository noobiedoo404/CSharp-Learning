using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection.Models
{
    public class Person : IPerson
    {
        public IHome _home;

        //no need after resolving coupling using DI
        public IEducationalInstitute _school;

        //no need after resolving coupling using DI
        //public Hospital _hospital;

        // removing dependency via property injection
        public IEducationalInstitute school
        {
            set { _school = value; }
        }

        public Person(IHome home)
        {
            // removing dependency via constructor injection
            this._home = home;

            // removing dependency via property injection
            //this._school = new School();

            // removing dependency via method injection
            //this._hospital = new Hospital();
        }

        public void TakeRefuge()
        {
            this._home.ProvideShelter(this);
        }

        public void Study()
        {
            this._school.ProvideEducation(this);
        }

        // removing dependency via method injection
        public void GetTreatment(IHospital hospital)
        {
            hospital.Cure(this);
        }

    }
}
