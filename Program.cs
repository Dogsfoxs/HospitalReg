using HospitalReg.models;
using HospitalReg.services;

namespace HospitalReg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LogService logService = new LogService();
            HospitalService hospitalService = new HospitalService(logService);
            logService.WriteLog("Proqram ise salindi.");

            while (true)
            {
                try
                {
                    Console.WriteLine("\n=== XESTEXANA QEBUL SISTEMI ===");
                    Console.WriteLine("1. Hekim qebuluna yazil");
                    Console.WriteLine("2. Rezervasiyalara bax");
                    Console.WriteLine("0. Cixis");
                    Console.Write("Secim: ");
                    string? mainChoice = Console.ReadLine();

                    if (mainChoice == null || mainChoice == "0")
                    {
                        logService.WriteLog("Proqram baglandi.");
                        break;
                    }
                    else if (mainChoice == "2")
                    {
                        if (hospitalService.Reservations.Count == 0)
                        {
                            Console.WriteLine("Rezervasiya yoxdur.");
                        }
                        else
                        {
                            foreach (var r in hospitalService.Reservations)
                            {
                                Console.WriteLine($"#{r.Id} | {r.Tarix} {r.Saat} | {r.SobeAdi} | {r.HekimAdi} | {r.User.Ad} {r.User.Soyad}");
                            }
                        }
                        continue;
                    }
                    else if (mainChoice != "1")
                    {
                        Console.WriteLine("Yanlis secim!");
                        continue;
                    }

                    User user = new User();
                    Console.Write("Ad: ");
                    user.Ad = Console.ReadLine() ?? "";
                    Console.Write("Soyad: ");
                    user.Soyad = Console.ReadLine() ?? "";
                    Console.Write("Email: ");
                    user.Email = Console.ReadLine() ?? "";
                    Console.Write("Telefon: ");
                    user.Telefon = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(user.Ad) || string.IsNullOrWhiteSpace(user.Soyad))
                    {
                        Console.WriteLine("Ad ve soyad bos ola bilmez!");
                        continue;
                    }

                    // Sobe secimi
                    Console.WriteLine("\nSobeler:");
                    for (int i = 0; i < hospitalService.Departments.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {hospitalService.Departments[i].Ad}");
                    }
                    Console.Write("Sobe nomresi secin: ");
                    int sobeIndex;
                    if (!int.TryParse(Console.ReadLine(), out sobeIndex) || sobeIndex < 1 || sobeIndex > hospitalService.Departments.Count)
                    {
                        Console.WriteLine("Yanlis sobe secimi!");
                        continue;
                    }
                    Department secilenSobe = hospitalService.Departments[sobeIndex - 1];

                    // Hekim secimi
                    Console.WriteLine($"\n{secilenSobe.Ad} hekimleri:");
                    for (int i = 0; i < secilenSobe.Hekimler.Count; i++)
                    {
                        Doctor d = secilenSobe.Hekimler[i];
                        Console.WriteLine($"{i + 1}. {d.Adi} {d.Soyadi} ({d.IsTecrubesi} il tecrube)");
                    }
                    Console.Write("Hekim nomresi secin: ");
                    int hekimIndex;
                    if (!int.TryParse(Console.ReadLine(), out hekimIndex) || hekimIndex < 1 || hekimIndex > secilenSobe.Hekimler.Count)
                    {
                        Console.WriteLine("Yanlis hekim secimi!");
                        continue;
                    }
                    Doctor secilenHekim = secilenSobe.Hekimler[hekimIndex - 1];

                    // Tarix secimi
                    Console.Write($"Tarix daxil edin (mes: {DateTime.Today:yyyy-MM-dd}, bos qoysaniz bu gun): ");
                    string tarix = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(tarix))
                    {
                        tarix = DateTime.Today.ToString("yyyy-MM-dd");
                    }

                    // Saat secimi (rekursiya ile)
                    string secilenSaat = hospitalService.SaatSec(secilenHekim, tarix);

                    // Yadda saxla
                    hospitalService.AddReservation(user, secilenSobe, secilenHekim, tarix, secilenSaat);

                    string baslamaSaati = secilenSaat.Split('-')[0];
                    Console.WriteLine($"\nTesekkurler {user.Ad} {user.Soyad}, siz {tarix} tarixinde saat {baslamaSaati}-de {secilenHekim.Adi} hekimin qebuluna yazildiniz.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xeta bas verdi: " + ex.Message);
                    logService.WriteLog("Program xetasi: " + ex.Message);
                }
            }
        }
    }
}
