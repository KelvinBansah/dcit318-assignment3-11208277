using System;
using System.Collections.Generic;
using System.Linq;

// Generic Repository
public class Repository<T>
{
    private readonly List<T> items = new();

    public void Add(T item) => items.Add(item);

    public List<T> GetAll() => new List<T>(items);

    public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);

    public bool Remove(Func<T, bool> predicate)
    {
        var item = items.FirstOrDefault(predicate);
        if (item == null) return false;
        return items.Remove(item);
    }
}

// Patient class
public class Patient
{
    public int Id { get; }
    public string Name { get; }
    public int Age { get; }
    public string Gender { get; }

    public Patient(int id, string name, int age, string gender)
    {
        Id = id;
        Name = name;
        Age = age;
        Gender = gender;
    }

    public override string ToString() => $"[{Id}] {Name}, {Age} yrs, {Gender}";
}

// Prescription class
public class Prescription
{
    public int Id { get; }
    public int PatientId { get; }
    public string MedicationName { get; }
    public DateTime DateIssued { get; }

    public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
    {
        Id = id;
        PatientId = patientId;
        MedicationName = medicationName;
        DateIssued = dateIssued;
    }

    public override string ToString() => $"Prescription {Id}: {MedicationName} (Issued: {DateIssued:yyyy-MM-dd})";
}

// HealthSystemApp
public class HealthSystemApp
{
    private readonly Repository<Patient> _patientRepo = new();
    private readonly Repository<Prescription> _prescriptionRepo = new();
    private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

    public void SeedData()
    {
        // Add Patients
        _patientRepo.Add(new Patient(1, "Alice Smith", 29, "Female"));
        _patientRepo.Add(new Patient(2, "Brian Johnson", 45, "Male"));
        _patientRepo.Add(new Patient(3, "Carla Gomez", 34, "Female"));

        // Add Prescriptions (some multiple for a patient)
        _prescriptionRepo.Add(new Prescription(101, 1, "Amoxicillin 500mg", DateTime.Now.AddDays(-10)));
        _prescriptionRepo.Add(new Prescription(102, 1, "Ibuprofen 200mg", DateTime.Now.AddDays(-5)));
        _prescriptionRepo.Add(new Prescription(201, 2, "Lisinopril 10mg", DateTime.Now.AddDays(-20)));
        _prescriptionRepo.Add(new Prescription(301, 3, "Metformin 500mg", DateTime.Now.AddDays(-2)));
        _prescriptionRepo.Add(new Prescription(302, 3, "Atorvastatin 20mg", DateTime.Now.AddDays(-1)));
    }

    public void BuildPrescriptionMap()
    {
        _prescriptionMap.Clear();

        foreach (var p in _prescriptionRepo.GetAll())
        {
            if (!_prescriptionMap.TryGetValue(p.PatientId, out var list))
            {
                list = new List<Prescription>();
                _prescriptionMap[p.PatientId] = list;
            }
            list.Add(p);
        }
    }

    public void PrintAllPatients()
    {
        var patients = _patientRepo.GetAll();
        Console.WriteLine("All Patients:");
        foreach (var p in patients)
        {
            Console.WriteLine($"  {p}");
        }
    }

    public List<Prescription> GetPrescriptionsByPatientId(int patientId)
    {
        if (_prescriptionMap.TryGetValue(patientId, out var list))
            return new List<Prescription>(list);

        return new List<Prescription>();
    }

    public void PrintPrescriptionsForPatient(int patientId)
    {
        var patient = _patientRepo.GetById(p => (p as Patient)!.Id == patientId);
        if (patient == null)
        {
            Console.WriteLine($"No patient found with ID {patientId}");
            return;
        }

        var prescriptions = GetPrescriptionsByPatientId(patientId);
        Console.WriteLine($"\nPrescriptions for {patient.Name} (ID: {patientId}):");

        if (!prescriptions.Any())
        {
            Console.WriteLine("  No prescriptions found.");
            return;
        }

        foreach (var rx in prescriptions)
        {
            Console.WriteLine($"  {rx}");
        }
    }
}

// Program / Main
public static class Program
{
    public static void Main()
    {
        var app = new HealthSystemApp();

        // 1. Seed data
        app.SeedData();

        // 2. Build prescription map
        app.BuildPrescriptionMap();

        // 3. Print all patients
        app.PrintAllPatients();

        // 4. Pick a patient ID to print prescriptions for (example: patient 3)
        int patientIdToInspect = 3;
        app.PrintPrescriptionsForPatient(patientIdToInspect);

        // Example: also show patient 1
        app.PrintPrescriptionsForPatient(1);
    }
}
