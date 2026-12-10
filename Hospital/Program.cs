using Hospital.Data;
using Hospital.Models;

namespace Hospital
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var context = new HospitalContext();
            //добавяне

            //bolnica
           Hospitals hospital = new Hospitals()
            {
                Name = "TestHospital",
                Rooms = 500
                
            };
            context.Hospitals.Add(hospital);
           
            context.SaveChanges();
            //pacient

             var hospitalID = context.Hospitals.Find(1);


            if (hospitalID != null) 
            {
                Patient patient = new Patient();
                patient.Name = "Test";
                patient.Diagnoses = "Bolki v stomaha";
                patient.Hospital= hospitalID;
                context.Patients.Add(patient);
                context.SaveChanges();
            }
            //печатане

            //обновяване

            //изтриване
        }
    }
}
