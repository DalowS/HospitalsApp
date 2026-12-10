using Hospital.Data;
using Hospital.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital
{
    internal class Program
    {
        static void AddHospital(Hospitals hospital)
        {
            var context = new HospitalContext();
            Console.WriteLine("Въведи име за болница");
            hospital.Name = Console.ReadLine();
            Console.WriteLine($"Въведи Брой стаи за {hospital.Name}");
            hospital.Rooms = int.Parse(Console.ReadLine());
            context.Hospitals.Add(hospital);
            context.SaveChanges();
        }
        static void AddPatient(Patient patient,Hospitals hospital)
        {
            var context = new HospitalContext();
            hospital = context.Hospitals
             .Include(hospital => hospital.Patients)
             .FirstOrDefault(hospital => hospital.Id == 1);

            if (hospital != null)
            {
                
                Console.WriteLine("Въведи име за Пациента");
                patient.Name = Console.ReadLine();
                Console.WriteLine("Въведи диагноза за Пациента");
                patient.Diagnoses = Console.ReadLine();
                patient.Hospital = hospital;
                context.Patients.Add(patient);
                context.SaveChanges();
            }
        }
        static void PrintInfo(HospitalContext context)
        {
            foreach (var item in context.Patients)
            {
                Console.WriteLine($"{item.Name} е с диагноза {item.Diagnoses}");
            }

        }
        static void Update(Patient patient,HospitalContext context)
        {
            int patientid = int.Parse(Console.ReadLine());
            patient = context.Patients.Find(patientid);

            if (patient != null)
            {
                Console.WriteLine("Въведи диагноза за Пациента");
                patient.Diagnoses = Console.ReadLine();
                context.SaveChanges();
            }
        }
        static void Delete(Patient patient,HospitalContext context)
        {
            int patientid =int.Parse(Console.ReadLine());
            patient = context.Patients.Find(patientid);

            if (patient != null)
            {
                context.Patients.Remove(patient);
                context.SaveChanges();
                Console.WriteLine("Пациента е изтрит!");
            }
        }
        static void Main(string[] args)
        {
            Hospitals hospital = new Hospitals();
            Patient patient = new Patient();
            var context = new HospitalContext();
            //добавяне
          
            //bolnica
            
            AddHospital(hospital);
            //pacient
             AddPatient(patient, hospital);
            //печатане
            PrintInfo(context);
          
            //обновяване

            Update(patient, context);
            PrintInfo(context);
            //изтриване
            Delete(patient, context);
            PrintInfo(context);
        }
    }
}
