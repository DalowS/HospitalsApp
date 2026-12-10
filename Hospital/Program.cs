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
            /*Hospitals hospital = new Hospitals()
            {
                Name = "TestHospital",
                Rooms = 500
                
            };
            context.Hospitals.Add(hospital);
           
            context.SaveChanges();*/
            //pacient
          var hospitalid = context.Hospitals.Find(1);
            Patient patient = new Patient();
            patient.Name = "Test";
            patient.Diagnoses = "Bolki v stomaha";

            context.Patients.Add(patient);
            context.SaveChanges();
            //печатане

            //обновяване

            //изтриване
        }
    }
}
