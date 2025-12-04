using System;

// Tüm nesnelerin atası olan soyut (abstract) sınıf.
public abstract class KuantumNesnesi
{
    // Özellikler
    public string ID { get; private set; } // Nesnenin kimliği.
    public int TehlikeSeviyesi { get; private set; } // 1-10 arası bir sayı.

    private double _stabilite;

    // Stabilite Kapsülleme (Encapsulation): 0 ile 100 arasında kalmasını sağlar.
    public double Stabilite
    {
        get { return _stabilite; }
        set
        {
            if (value > 100)
            {
                _stabilite = 100; // Stabilite 100'den büyük olamaz.
            }
            else if (value <= 0) // Kuantum Çöküşü (Quantum Collapse) şartı.
            {
                _stabilite = 0;
                // Stabilite 0 veya altına düştüğünde custom hata fırlatılır.
                throw new KuantumCokusuException($"Patlayan Nesne ID: {ID} - Stabilite %0'ın altına düştü!");
            }
            else
            {
                _stabilite = value;
            }
        }
    }

    // Kurucu Metot (Constructor)
    public KuantumNesnesi(string id, double baslangicStabilite, int tehlike)
    {
        ID = id;
        // Kapsüllenmiş Stabilite set'i çağrılır, böylece ilk atamada bile 0-100 kontrolü yapılır.
        Stabilite = baslangicStabilite;
        TehlikeSeviyesi = tehlike;
    }

    // Abstract Metot: Alt sınıflar bunu kendine göre dolduracak.
    public abstract void AnalizEt();

    // Somut Metot: Nesnenin ID'sini ve o anki stabilitesini döndürür.
    public string DurumBilgisi()
    {
        return $"[Nesne: {GetType().Name}] ID: {ID,-8} | Stabilite: {Stabilite:F2}% | Tehlike: {TehlikeSeviyesi}";
    }
}