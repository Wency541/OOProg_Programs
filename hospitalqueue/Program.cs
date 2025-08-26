using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace QUEUES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> waitingQueue = new Queue<string>();
            Queue<string> examinationQueue = new Queue<string>();
            string dischargedPatients = "";

            while (true)
            {
                Console.WriteLine("\nHospital Management System");
                Console.WriteLine("Options:\n" +
                    "1. Admit new patient\n" +
                    "2. Call patient to examination (Waiting -> Examination)\n" +
                    "3. Discharge patient (Examination -> Discharged)\n" +
                    "4. View all queues\n" +
                    "5. Exit ");
                string user = Console.ReadLine();
                switch (user)
                {
                    case "1":
                        Console.WriteLine("Choose option: 1");
                        Console.WriteLine("Enter patient name:");
                        string Patient = Console.ReadLine();
                        waitingQueue.Enqueue(Patient);
                        Console.WriteLine($"Admitted: {Patient}");
                        break;

                    case "2":
                        Console.WriteLine("Choose option: 2");
                        if (waitingQueue.Count > 0)
                        {
                            string nextPatient = waitingQueue.Dequeue();
                            examinationQueue.Enqueue(nextPatient);
                            Console.WriteLine($"Called to examination: {nextPatient}");
                        }
                        else
                        {
                            Console.WriteLine("No patients in waiting queue.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("Choose option: 3");
                        if (examinationQueue.Count > 0)
                        {
                            string dischargedPatient = examinationQueue.Dequeue();
                            if (dischargedPatients.Length > 0)
                            {
                                dischargedPatients += "\n";
                            }
                            dischargedPatients += dischargedPatient;
                            Console.WriteLine($"Discharged: {dischargedPatient}");
                        }
                        else
                        {
                            Console.WriteLine("No patients in examination queue.");
                        }
                        break;
                    case "4":
                        Console.WriteLine("Choose option: 4");
                        Console.WriteLine("Waiting Room Queue:");
                        foreach (var patient in waitingQueue)
                        {
                            Console.WriteLine(" - " + patient);
                        }
                        Console.WriteLine("\nExamination Queue:");
                        foreach (var patient in examinationQueue)
                        {
                            Console.WriteLine(" - " + patient);
                        }
                        Console.WriteLine("\nDischarged Patients:");
                        Console.WriteLine(" - " + dischargedPatients);
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Invalid Option! Try again.\n ");
                        break;


                }

            }
        }
    }
}