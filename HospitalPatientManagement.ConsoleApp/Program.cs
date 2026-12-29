using HospitalPatientManagement.ConsoleApp.Dto;
using HospitalPatientManagement.ConsoleApp.Service;

class Program
{
    static PatientService patientService = new PatientService();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=================================");
            Console.WriteLine("   PATIENT MANAGEMENT SYSTEM");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Add Patient");
            Console.WriteLine("2. View All Patients");
            Console.WriteLine("3. Update Patient");
            Console.WriteLine("4. Delete Patient");
            Console.WriteLine("5. Exit");
            Console.WriteLine("=================================");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    AddPatient();
                    break;
                case "2":
                    ViewPatients();
                    break;
                case "3":
                    UpdatePatient();
                    break;
                case "4":
                    DeletePatient();
                    break;
                case "5":
                    Console.WriteLine("\nThank you! Exiting...");
                    return;
                default:
                    Console.WriteLine("\nInvalid choice!");
                    break;
            }

            // Ask if user wants to do another task
            Console.Write("\nDo you want to do another task? (y/n): ");
            string answer = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (answer != "y")
            {
                Console.WriteLine("\nThank you! Exiting...");
                break;
            }
        }
    }

    static void AddPatient()
    {
        Console.Clear();
        Console.WriteLine("=== ADD NEW PATIENT ===\n");

        Console.Write("Patient Name: ");
        string patientName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
        {
            Console.WriteLine("Invalid age!");
            return;
        }

        Console.Write("Gender (Male/Female/Other): ");
        string gender = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Phone: ");
        string phone = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(patientName) || string.IsNullOrWhiteSpace(phone))
        {
            Console.WriteLine("Patient Name and Phone are required!");
            return;
        }

        Patient patient = new Patient
        {
            PatientName = patientName,
            Age = age,
            Gender = gender,
            Phone = phone
        };

        bool isSuccess = patientService.AddPatient(patient);

        if (isSuccess)
            Console.WriteLine("\nPatient added successfully!");
        else
            Console.WriteLine("\nFailed to add patient.");
    }

    static void ViewPatients()
    {
        Console.Clear();
        Console.WriteLine("=== ALL PATIENTS ===\n");

        List<Patient> patients = patientService.GetAllPatients();

        if (patients.Count == 0)
        {
            Console.WriteLine("No patients found.");
        }
        else
        {
            Console.WriteLine($"{"ID",-5} {"Patient Name",-25} {"Age",-6} {"Gender",-12} {"Phone",-15}");
            Console.WriteLine(new string('-', 65));

            foreach (var p in patients)
            {
                Console.WriteLine($"{p.PatientId,-5} {p.PatientName,-25} {p.Age,-6} {p.Gender,-12} {p.Phone,-15}");
            }
        }
    }

    static void UpdatePatient()
    {
        Console.Clear();
        Console.WriteLine("=== UPDATE PATIENT ===\n");

        ViewPatientsSimple();

        Console.Write("\nEnter Patient ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID!");
            return;
        }

        Patient? patient = patientService.GetPatientById(id);

        if (patient == null)
        {
            Console.WriteLine("Patient not found!");
            return;
        }

        Console.WriteLine($"\nCurrent Name: {patient.PatientName}");
        Console.Write("New Name (press Enter to keep): ");
        string name = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(name))
            patient.PatientName = name;

        Console.WriteLine($"Current Age: {patient.Age}");
        Console.Write("New Age (press Enter to keep): ");
        string ageInput = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(ageInput) && int.TryParse(ageInput, out int newAge) && newAge > 0)
            patient.Age = newAge;

        Console.WriteLine($"Current Gender: {patient.Gender}");
        Console.Write("New Gender (press Enter to keep): ");
        string gender = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(gender))
            patient.Gender = gender;

        Console.WriteLine($"Current Phone: {patient.Phone}");
        Console.Write("New Phone (press Enter to keep): ");
        string phone = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(phone))
            patient.Phone = phone;

        bool isSuccess = patientService.UpdatePatient(patient);

        if (isSuccess)
            Console.WriteLine("\nPatient updated successfully!");
        else
            Console.WriteLine("\nFailed to update patient.");
    }

    static void DeletePatient()
    {
        Console.Clear();
        Console.WriteLine("=== DELETE PATIENT ===\n");

        ViewPatientsSimple();

        Console.Write("\nEnter Patient ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID!");
            return;
        }

        Patient? patient = patientService.GetPatientById(id);

        if (patient == null)
        {
            Console.WriteLine("Patient not found!");
            return;
        }

        Console.Write($"Are you sure you want to delete '{patient.PatientName}'? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() == "y")
        {
            bool isSuccess = patientService.DeletePatient(id);

            if (isSuccess)
                Console.WriteLine("Patient deleted successfully!");
            else
                Console.WriteLine("Failed to delete patient.");
        }
        else
        {
            Console.WriteLine("Deletion cancelled.");
        }
    }

    static void ViewPatientsSimple()
    {
        List<Patient> patients = patientService.GetAllPatients();

        if (patients.Count == 0)
        {
            Console.WriteLine("No patients found.");
            return;
        }

        Console.WriteLine($"{"ID",-5} {"Patient Name",-25} {"Phone",-15}");
        Console.WriteLine(new string('-', 45));

        foreach (var p in patients)
        {
            Console.WriteLine($"{p.PatientId,-5} {p.PatientName,-25} {p.Phone,-15}");
        }
    }
}
