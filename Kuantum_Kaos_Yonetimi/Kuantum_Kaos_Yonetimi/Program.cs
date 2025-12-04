using System;
using System.Collections.Generic;
using System.Linq;

// Bu dosya, C# .NET 8.0 Console şablonunda Program.cs dosyası içine yazılmalıdır.
public class Program
{
    // Nesneleri saklamak için Generic List<KuantumNesnesi> kullanılır.
    private static List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
    private static Random random = new Random();
    private static int idCounter = 1000;

    public static void Main(string[] args)
    {
        // Program sonsuz bir döngü (while) içinde çalışmalıdır.
        while (true)
        {
            try
            {
                MenuGoster();
                string secim = Console.ReadLine();
                Console.WriteLine(new string('-', 40));

                switch (secim)
                {
                    case "1":
                        YeniNesneEkle();
                        break;
                    case "2":
                        EnvanteriListele();
                        break;
                    case "3":
                        NesneyiAnalizEt();
                        break;
                    case "4":
                        AcilDurumSogutmasiYap();
                        break;
                    case "5":
                        Console.WriteLine("Ambardan çıkış yapılıyor... Görev sonu.");
                        return; // Programı sonlandır
                    default:
                        Console.WriteLine("Hatalı seçim! Lütfen 1-5 arasında bir değer girin.");
                        break;
                }

                Console.WriteLine(new string('=', 40));
                Console.WriteLine("\nBir sonraki tur için ENTER'a basın...");
                Console.ReadKey();

            }
            // Game Over: KuantumCokusuException yakalanırsa (try-catch), program sonlanır.
            catch (KuantumCokusuException ex)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\n************************************************************");
                Console.WriteLine("!!! Kuantum Çöküşü Algılandı !!!");
                Console.WriteLine($"Hata Detayı: {ex.Message}");
                Console.WriteLine("************************************************************");
                Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR..."); // Büyük harflerle yazdırılır.
                Console.ResetColor();
                return; // Programı sonlandır.
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Beklenmedik bir hata oluştu: {ex.Message}");
                Console.ResetColor();
            }
        }
    }

    private static void MenuGoster()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("************************************************************");
        Console.WriteLine("KUANTUM AMBARI KONTROL PANELİ");
        Console.WriteLine("************************************************************");
        Console.WriteLine("1. Yeni Nesne Ekle (Rastgele Veri/Karanlık Madde/Anti Madde üretir)");
        Console.WriteLine("2. Tüm Envanteri Listele (Durum Raporu)");
        Console.WriteLine("3. Nesneyi Analiz Et (ID isteyerek)");
        Console.WriteLine("4. Acil Durum Soğutması Yap (Sadece IKritik olanlar için!)");
        Console.WriteLine("5. Çıkış");
        Console.WriteLine("************************************************************");
        Console.ResetColor();
        Console.Write("Seçiminiz: ");
    }

    private static void YeniNesneEkle()
    {
        string newId = $"Q{idCounter++}";
        double stabilite = random.Next(50, 101); // 50-100 arası başlar
        int tehlike = random.Next(1, 11); // 1-10 arası

        // Rastgele nesne türü seçimi
        int nesneTuru = random.Next(1, 4);
        KuantumNesnesi yeniNesne;

        switch (nesneTuru)
        {
            case 1:
                yeniNesne = new VeriPaketi(newId, stabilite, tehlike);
                break;
            case 2:
                yeniNesne = new KaranlikMadde(newId, stabilite, tehlike);
                break;
            case 3:
                yeniNesne = new AntiMadde(newId, stabilite, tehlike);
                break;
            default:
                yeniNesne = new VeriPaketi(newId, stabilite, tehlike);
                break;
        }

        envanter.Add(yeniNesne);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Başarılı: Yeni Nesne Eklendi -> {yeniNesne.DurumBilgisi()}");
        Console.ResetColor();
    }

    private static void EnvanteriListele()
    {
        if (envanter.Count == 0)
        {
            Console.WriteLine("Envanterde hiç nesne bulunmuyor.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- ENVANTER DURUM RAPORU ---");
        Console.ResetColor();

        // Polimorfizm: Döngü içinde hepsinin DurumBilgisi() metodu çağrılır.
        foreach (var nesne in envanter)
        {
            Console.WriteLine(nesne.DurumBilgisi());
        }
    }

    private static void NesneyiAnalizEt()
    {
        Console.Write("Analiz edilecek nesnenin ID'sini girin: ");
        string id = Console.ReadLine().ToUpper();

        KuantumNesnesi nesne = envanter.FirstOrDefault(n => n.ID == id);

        if (nesne == null)
        {
            Console.WriteLine($"Hata: ID '{id}' ile eşleşen nesne bulunamadı.");
            return;
        }

        Console.WriteLine($"Nesne Analizi: {nesne.ID} - {nesne.GetType().Name}");
        nesne.AnalizEt(); // Polimorfik çağrı
        Console.WriteLine($"Güncel Stabilite: {nesne.Stabilite:F2}%");
    }

    private static void AcilDurumSogutmasiYap()
    {
        Console.Write("Soğutulacak nesnenin ID'sini girin: ");
        string id = Console.ReadLine().ToUpper();

        KuantumNesnesi nesne = envanter.FirstOrDefault(n => n.ID == id);

        if (nesne == null)
        {
            Console.WriteLine($"Hata: ID '{id}' ile eşleşen nesne bulunamadı.");
            return;
        }

        // Type Checking: Nesnenin IKritik olup olmadığı kontrol edilir (is anahtar kelimesi ile).
        if (nesne is IKritik kritikNesne)
        {
            Console.WriteLine($"Acil Soğutma Başlatılıyor: {nesne.ID} - {nesne.GetType().Name}");
            kritikNesne.AcilDurumSogutmasi();
            Console.WriteLine($"Yeni Stabilite: {nesne.Stabilite:F2}%");
        }
        else
        {
            // Eğer sıradan bir VeriPaketi ise hata verilir.
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Hata: Bu nesne ({nesne.GetType().Name}) soğutulamaz! IKritik arayüzünü uygulamıyor.");
            Console.ResetColor();
        }
    }
}