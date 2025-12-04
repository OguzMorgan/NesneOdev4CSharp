using System;

// KuantumNesnesi'nden türeyen tehlikeli nesne. IKritik arayüzünü uygular (Implement).
public class KaranlikMadde : KuantumNesnesi, IKritik
{
    public KaranlikMadde(string id, double stabilite, int tehlike) : base(id, stabilite, tehlike) { }

    public override void AnalizEt()
    {
        Console.WriteLine("Karanlık Madde Analizi Başlatıldı...");
        Stabilite -= 15; // Stabilite 15 birim düşer.
    }

    public void AcilDurumSogutmasi() // IKritik arayüz metodu
    {
        // Stabilitesi +50 artar (Max 100 olacak şekilde).
        Stabilite += 50;
        Console.WriteLine($"-> Başarılı: Karanlık Madde Acil Soğutması Yapıldı. Yeni Stabilite: {Stabilite:F2}%");
    }
}