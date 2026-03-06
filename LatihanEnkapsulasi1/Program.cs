RekeningBank newRekening = new RekeningBank("123456789");

string pilihan;
double jumlah;

while (true)
{
    Console.Clear();

    Console.WriteLine("Selamat datang di atm Moklet");
    Console.WriteLine("1. Display Info Rekening");
    Console.WriteLine("2. Setor Uang");
    Console.WriteLine("3. Tarik uang");
    Console.WriteLine("4. Keluar");
    Console.WriteLine("Pilihan Anda: ");
    pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        newRekening.DisplayInfo();
    }
    else if (pilihan == "2")
    {
        Console.Write("\nMasukkan jumlah uang: Rp ");
        jumlah = double.Parse(Console.ReadLine());

        newRekening.setoruang(jumlah);
    }
    else if (pilihan == "3")
    {
        Console.Write("\nMasukkan jumlah uang: Rp ");
        jumlah = double.Parse(Console.ReadLine());

        newRekening.Tarikuang(jumlah);
    }
    else if (pilihan == "4")
    {
        Console.WriteLine("Terima kasih telah menggunakan layanan ATM MOKLET");
        break;
    }
    else
    {
        Console.WriteLine("Pilihan anda tidak valid");
    }
    Console.ReadLine();
}

public class RekeningBank
{
    private double _saldo;
    private string _noRekening;
    
    public double Saldo
    {
        get {  return _saldo; }
        set
        {
            if (value < 0) _saldo = value;
            else Console.WriteLine("Nilai saldo tidak boleh negatif!");
        }
    }

    public string NoRekening
    {
        get { return _noRekening; }
    }

    public RekeningBank (string rekening)
    {
        _saldo = 100000;
        _noRekening = rekening;
    }

    public void Tarikuang(double jumlah)
    {
        if (jumlah > 0)
        {
            if (Saldo >= jumlah)
            {
                Saldo -= jumlah;
            }
            else
            {
                Console.WriteLine("Saldo tidak mencukupi");
            }
        }
        else
        {
            Console.WriteLine("Jumlah uang tidak valid!");
        }
    }
    public void setoruang(double jumlah)
    {
        if (jumlah > 0)
        {
            Console.WriteLine("Berhasil setor uang");
        }
        else
        {
            Console.WriteLine("Jumlah uang tidak valid!");
        }
    }
    public void DisplayInfo()
    {
        Console.WriteLine("\nDisplay Info Rekening");
        Console.WriteLine($"No: Rekening: {NoRekening}");
        Console.WriteLine($"Saldo saat ini: Rp {Saldo}");
    }
}