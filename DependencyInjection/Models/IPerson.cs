namespace DependencyInjection.Models
{
    public interface IPerson
    {
        IEducationalInstitute school { set; }

        void GetTreatment(IHospital hospital);
        void Study();
        void TakeRefuge();
    }
}