namespace KlinikRandevu.Entities;

public class Hasta : Kisi
{
    private string _tcKimlikNo = "";
    private DateOnly _dogumTarihi;

    public string TcKimlikNo
    {
        get => _tcKimlikNo;
        set
        {
            if (value is null || value.Length != 11 || !value.All(char.IsAsciiDigit))
                throw new ArgumentException("TC kimlik numarası 11 rakamdan oluşmalıdır.");

            _tcKimlikNo = value;
        }
    }

    public DateOnly DogumTarihi
    {
        get => _dogumTarihi;
        set
        {
            if (value > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Doğum tarihi gelecekte olamaz.");

            _dogumTarihi = value;
        }
    }

    public Cinsiyet Cinsiyet { get; set; }

    public string Telefon { get; set; } = "";

    /// <summary>Yaş saklanmaz, doğum tarihinden hesaplanır. Böylece hep güncel kalır.</summary>
    public int Yas
    {
        get
        {
            DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);
            int yas = bugun.Year - DogumTarihi.Year;
            DateOnly buYilkiDogumGunu = DogumTarihi.AddYears(yas);

            // Bu yılki doğum günü henüz gelmediyse bir yaş küçüktür.
            if (buYilkiDogumGunu > bugun)
                yas = yas - 1;

            return yas;
        }
    }

    public override Rol Rol => Rol.Hasta;
}
