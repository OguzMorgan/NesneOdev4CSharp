using System;

// KuantumNesnesi sınıfından türeyen sıradan, güvenli veri.
public class VeriPaketi : KuantumNesnesi
{
    // VeriPaketi IKritik arayüzünü uygulamaz.
    public VeriPaketi(string id, double stabilite, int tehlike) : base(id, stabilite, tehlike) { }

    public override void AnalizEt()
    {
        Console.WriteLine("Veri içeriği okundu."); // Ekrana bu mesaj yazar[cite: 32].
        Stabilite -= 5; // Stabilite sadece 5 birim düşer[cite: 32].
    }
}