using System;

abstract class Developer                                    
{
    private string _nama = "";                              
    private int _fitur, _bug;

    public string Nama
    {
        get { return _nama; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nama wajib diisi");
            _nama = value.Trim();
        }
    }
    public int Fitur
    {
        get { return _fitur; }
        set
        {
            if (value < 0) throw new ArgumentException("Fitur tidak boleh negatif");
            _fitur = value;
        }
    }
    public int Bug
    {
        get { return _bug; }
        set
        {
            if (value < 0) throw new ArgumentException("Bug tidak boleh negatif");
            _bug = value;
        }
    }

    protected Developer(string nama, int fitur, int bug)
    {
        Nama = nama;
        Fitur = fitur;
        Bug = bug;
    }

    public abstract decimal HitungSkor();                   
    public abstract decimal HitungGaji();


    public static Developer Buat(string status, string nama, int fitur, int bug)
    {
        if (status == "Full Time") return new FullTime(nama, fitur, bug);
        if (status == "Freelance") return new Freelance(nama, fitur, bug);
        throw new ArgumentException("Pilih status kontrak");
    }
}
// inherit class developer untuk class fulltime dan class freelance
class FullTime : Developer                                 
{
    public FullTime(string nama, int fitur, int bug) : base(nama, fitur, bug) { }

    public override decimal HitungSkor()                   
    {
        // kasih batasan biar nilainya ga sampe 0 
        return Math.Max(0, 10 * Fitur - 5 * Bug);
    }
    public override decimal HitungGaji()
    {
        
        return 5000000 + HitungSkor() * 20000;
    }
}

class Freelance : Developer
{
    public Freelance(string nama, int fitur, int bug) : base(nama, fitur, bug) { }

    public override decimal HitungSkor()
    {
        if (Fitur == 0) return 0;                          
        return Math.Max(0, 100 * (1 - (2m * Bug) / (3m * Fitur)));
    }
    public override decimal HitungGaji()
    {
        decimal skor = HitungSkor();
        int tarif = skor >= 80 ? 500000 : skor >= 50 ? 400000 : 250000;
        return tarif * Fitur;
    }
}
