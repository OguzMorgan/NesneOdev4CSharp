using System;

// KuantumNesnesi'nden türeyen çok tehlikeli nesne. IKritik arayüzünü uygular.
public class AntiMadde : KuantumNesnesi, IKritik
{
    // Constructor
    public AntiMadde(string id, double stabilite, int tehlike) : base(id, stabilite, tehlike) { }

    public override void AnalizEt()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("!!! Evrenin dokusu titriyor..."); // Uyarı verir.
        Console.ResetColor();

        Stabilite -= 25; // Her işlemde stabilitesi 25 birim düşer.
    }

    public void AcilDurumSogutmasi() // IKritik arayüz metodu
    {
        // Stabilitesi +50 artar (Max 100 olacak şekilde).
        Stabilite += 50;
        Console.WriteLine($"-> KRİTİK: Anti-Madde Acil Soğutması Uygulandı! Yeni Stabilite: {Stabilite:F2}%");
    }
}