using System.Text.Json;
using HospitalReg.models;

namespace HospitalReg.services
{
    public class HospitalService
    {
        private string jsonFolder;
        private string departmentsPath;
        private string reservationsPath;
        private LogService logService;

        public List<Department> Departments = new List<Department>();
        public List<Reservation> Reservations = new List<Reservation>();
        public string[] Saatlar = { "09:00-11:00", "12:00-14:00", "15:00-17:00" };

        public HospitalService(LogService logService)
        {
            this.logService = logService;
            jsonFolder = Path.Combine(LogService.GetProjectFolder(), "jsonoutputs");
            Directory.CreateDirectory(jsonFolder);

            departmentsPath = Path.Combine(jsonFolder, "departments.json");
            reservationsPath = Path.Combine(jsonFolder, "reservations.json");

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(departmentsPath))
                {
                    string json = File.ReadAllText(departmentsPath);
                    Departments = JsonSerializer.Deserialize<List<Department>>(json) ?? new List<Department>();
                }
                else
                {
                    Departments = CreateDefaultDepartments();
                    SaveDepartments();
                }

                if (File.Exists(reservationsPath))
                {
                    string json = File.ReadAllText(reservationsPath);
                    Reservations = JsonSerializer.Deserialize<List<Reservation>>(json) ?? new List<Reservation>();
                }
                else
                {
                    Reservations = new List<Reservation>();
                    SaveReservations();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Melumatlar oxunarken xeta oldu: " + ex.Message);
                logService.WriteLog("LoadData xetasi: " + ex.Message);
                Departments = CreateDefaultDepartments();
                Reservations = new List<Reservation>();
            }
        }

        private List<Department> CreateDefaultDepartments()
        {
            return new List<Department>
            {
                new Department
                {
                    Ad = "Pediatriya",
                    Hekimler = new List<Doctor>
                    {
                        new Doctor { Adi = "Hesen", Soyadi = "Eliyev", IsTecrubesi = 10 },
                        new Doctor { Adi = "Aysel", Soyadi = "Memmedova", IsTecrubesi = 7 },
                        new Doctor { Adi = "Kamran", Soyadi = "Hesenov", IsTecrubesi = 12 }
                    }
                },
                new Department
                {
                    Ad = "Travmatologiya",
                    Hekimler = new List<Doctor>
                    {
                        new Doctor { Adi = "Orxan", Soyadi = "Quliyev", IsTecrubesi = 9 },
                        new Doctor { Adi = "Nigar", Soyadi = "Sadiqova", IsTecrubesi = 6 }
                    }
                },
                new Department
                {
                    Ad = "Stamotologiya",
                    Hekimler = new List<Doctor>
                    {
                        new Doctor { Adi = "Elvin", Soyadi = "Kerimov", IsTecrubesi = 8 },
                        new Doctor { Adi = "Leman", Soyadi = "Rzayeva", IsTecrubesi = 5 },
                        new Doctor { Adi = "Tural", Soyadi = "Abbasov", IsTecrubesi = 11 },
                        new Doctor { Adi = "Sevinc", Soyadi= "Babayeva", IsTecrubesi = 4 }
                    }
                }
            };
        }

        private void SaveDepartments()
        {
            string json = JsonSerializer.Serialize(Departments, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(departmentsPath, json);
        }

        private void SaveReservations()
        {
            string json = JsonSerializer.Serialize(Reservations, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(reservationsPath, json);
        }

        public bool IsReserved(string doctorId, string tarix, string saat)
        {
            foreach (var r in Reservations)
            {
                if (r.DoctorId == doctorId && r.Tarix == tarix && r.Saat == saat)
                {
                    return true;
                }
            }
            return false;
        }

        public string SaatSec(Doctor doctor, string tarix)
        {
            Console.WriteLine($"\n{doctor.Adi} {doctor.Soyadi} ucun {tarix} tarixinde saatlar:");
            for (int i = 0; i < Saatlar.Length; i++)
            {
                bool reserved = IsReserved(doctor.Id, tarix, Saatlar[i]);
                string status = reserved ? "rezerv olunub" : "rezerv olunmayib";
                Console.WriteLine($"{i + 1}. {Saatlar[i]} - {status}");
            }

            Console.Write("Saat nomresi secin (1-3): ");
            string input = Console.ReadLine() ?? "";
            int secim;
            if (!int.TryParse(input, out secim) || secim < 1 || secim > Saatlar.Length)
            {
                Console.WriteLine("Duzgun nomre daxil edin!");
                return SaatSec(doctor, tarix);
            }

            string secilenSaat = Saatlar[secim - 1];
            if (IsReserved(doctor.Id, tarix, secilenSaat))
            {
                Console.WriteLine("Hemen vaxt artiq rezerv olunub zehmet olmasa basqa bir vaxt secin.");
                logService.WriteLog($"Rezerv olunmus saat secildi: {doctor.Adi} {doctor.Soyadi}, {tarix} {secilenSaat}");
                return SaatSec(doctor, tarix); // rekursiya
            }

            return secilenSaat;
        }

        public void AddReservation(User user, Department dep, Doctor doc, string tarix, string saat)
        {
            Reservation res = new Reservation
            {
                Tarix = tarix,
                Saat = saat,
                SobeAdi = dep.Ad,
                DoctorId = doc.Id,
                HekimAdi = doc.Adi + " " + doc.Soyadi,
                User = user
            };

            Reservations.Add(res);
            SaveReservations();
            logService.WriteLog($"Yeni rezervasiya: {user.Ad} {user.Soyad} -> {doc.Adi} {doc.Soyadi}, {tarix} {saat}");
        }
    }
}
