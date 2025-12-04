using System;

public class KuantumCokusuException : Exception
{
    // C# custom exception'lar genellikle hata mesajını base (Exception) sınıfa iletir.
    public KuantumCokusuException(string message) : base(message)
    {
        // Mesaj, patlayan nesnenin ID'sini içerecektir.
    }
}