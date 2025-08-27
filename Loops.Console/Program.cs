using TestRedis.Console.Models;

// Loops
//for döngüsü
//for (başlangıç; koşul; artış)
//{
//    // Bu kod bloğu, koşul doğru olduğu sürece tekrar eder.
//}

//Kitap[] okumaListem = new Kitap[5];

//okumaListem[0] = new Kitap()
//{
//    Adi = "Suç ve Ceza",
//    Yazar = "Dostoyevski",
//    Sayfa = 671,
//    Turu = "Roman"
//};

//okumaListem[1] = new Kitap()
//{ Adi = "1984", Yazar = "George Orwell", Sayfa = 328, Turu = "Roman" };

//okumaListem[2] = new Kitap()
//{ Adi = "Fahrenheit 451", Yazar = "Ray Bradbury", Sayfa = 194, Turu = "Roman" };

//okumaListem[3] = new Kitap()
//{ Adi = "Hayvan Farmı", Yazar = "George Orwell", Sayfa = 112, Turu = "Roman" };

//okumaListem[4] = new Kitap()
//{ Adi = "Bülbülü Öldürmek", Yazar = "Harper Lee", Sayfa = 281, Turu = "Roman" };


//for döngüsü ile okumaListem dizisindeki kitapları ekrana yazdırma
//for (int i = 1; i<=5; i++)
//{
//    Console.WriteLine($"Kitap Adı: {okumaListem[i-1].Adi}, Yazar: {okumaListem[i-1].Yazar}, Sayfa: {okumaListem[i-1].Sayfa}, Türü: {okumaListem[i-1].Turu}");
//}

//foreach döngüsü
//foreach (dizi/kolleksiyon değişkeni in dizi/kolleksiyon)
//foreach (var kitap in okumaListem)
//{
//    Console.WriteLine($"Kitap Adı: {kitap.Adi}, Yazar: {kitap.Yazar}, Sayfa: {kitap.Sayfa}, Türü: {kitap.Turu}");
//}

// While döngüsü kosul doğru olduğu sürece kod bloğunu tekrarlar.
//int canavarCani = 100;
//int vurusGucu = 15;
//int vurusSayisi = 0;

//while (canavarCani > 0)
//{
//    Console.WriteLine($"Canavara vuruldu! Kalan can: {canavarCani}");
//    canavarCani = canavarCani - vurusGucu; // Canavarin canını azalt
//    vurusSayisi++;
//}

//Console.WriteLine("--------------------");
//Console.WriteLine($"Canavar yenildi! Toplam {vurusSayisi} vuruş yapıldı.");


Karsilama karsilamaNesnesi = new Karsilama();
Console.WriteLine(karsilamaNesnesi.BuyukHarfYap("bora saglam"));
Console.WriteLine(karsilamaNesnesi.BuyukHarfYap("mustafa hepsarilar"));

public class Karsilama
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public string Version { get; set; }

    // Parametresiz metot (void)
    //public void Mesaj()
    //{
    //    Console.WriteLine("**********************************");
    //    Console.WriteLine("*    Test Metot Console App      *");
    //    Console.WriteLine("*    C# 13.0 - .NET 9.0          *");
    //    Console.WriteLine("*    Author: Your Name           *");
    //    Console.WriteLine("**********************************");
    //    Console.WriteLine();
    //}

    // Parametreli metot (string)
    //public void Mesaj(string mesaj)
    //{
    //    Console.WriteLine("**********************************");
    //    Console.WriteLine("*    Test Metot Console App      *");
    //    Console.WriteLine("*    C# 13.0 - .NET 9.0          *");
    //    Console.WriteLine("*    Hosgeldiniz                 *");
    //    Console.WriteLine($"*    {mesaj}                    *");
    //    Console.WriteLine("**********************************");

    //}


    // Parametreli metot (string) ve deger döndüren (return) metot
    public string BuyukHarfYap(string orijinalMetin)
    {
        string sonuc = orijinalMetin.ToUpper();
        return sonuc;
    }


}