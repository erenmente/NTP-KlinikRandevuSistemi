namespace KlinikRandevu.Business;

/// <summary>
/// Bir iş kuralına uyulmadığında atılır. Mesajı kullanıcıya olduğu gibi gösterilebilir.
/// </summary>
public class IsKuraliHatasi : Exception
{
    public IsKuraliHatasi(string mesaj) : base(mesaj)
    {
    }
}
