

//var kart = new Kart();
//kart.Id = 1;
//kart.Marka = "Sick";
//Console.WriteLine("Başlangıç;" + kart.Durum);

//kart.ChangeStatus(KartDurumu.Tamirde);
//Console.WriteLine("İlk Durum: " + kart.Durum);

//////try
//////{
//////    kart.ChangeStatus(KartDurumu.Gönderildi);
//////}
//////catch (Exception ex)
//////{
//////    Console.WriteLine("Hata; " + ex.Message);
//////}

//////Console.WriteLine("Program Devam Ediyor.");

//enum KartDurumu
//{
//    Alındı,
//    Tamirde,
//    Hazır,
//    Gönderildi,

//}
//class Kart
//{
//    public int Id { get; set; }
//    public string Marka { get; set; } = "";

//    public KartDurumu Durum { get; set; }

//    public void ChangeStatus(KartDurumu newStatus)
//    {
//        if (Durum == KartDurumu.Alındı && newStatus == KartDurumu.Tamirde)
//        {
//            Durum = newStatus;
//        }
//        else if (Durum == KartDurumu.Tamirde && newStatus == KartDurumu.Hazır)
//        {
//            Durum = newStatus;
//        }

//        else if (Durum == KartDurumu.Hazır && newStatus == KartDurumu.Gönderildi)
//        {
//            Durum = newStatus;
//        }
//        else
//        {
//            throw new Exception("Bu geçiş yasak.");
//        }
//    }


//}







var kart1 = new Kart();
kart1.Id = 1;
kart1.Marka = " SICK ";


var kart2 = new Kart();
kart2.Id = 2;
kart2.Marka = " BANNER ";

var kart3 = new Kart();
kart3.Id = 3;
kart3.Marka = " SENSIVA ";

var kartlar = new List<Kart>();

kartlar.Add(kart1);
kartlar.Add(kart2);
kartlar.Add(kart3);

foreach (var kart in kartlar)
{
    Console.WriteLine(kart.Id + " - " + kart.Marka + " - " + kart.Durum);

}


Console.WriteLine("Kart Durumu: " + kart1.Durum);

    kart1.ChangeStatus(KartDurumu.KartTamirde);
    Console.WriteLine("İlk Durum: " + kart1.Durum);



    try
    {
        kart1.ChangeStatus(KartDurumu.KartSahibineGidiyor);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Hata; " + ex.Message);
    }

    Console.WriteLine("Program Devam Ediyor.");


enum KartDurumu
{
    KartAlındı,
    KartTamirde,
    KartTamirOldu,
    KartSahibineGidiyor,
}

class Kart
{
    public int Id { get; set; }
    public string Marka { get; set; } = "";

    public KartDurumu Durum { get; set; }

    public void ChangeStatus(KartDurumu newstatus)
    {
        if (Durum == KartDurumu.KartAlındı && newstatus == KartDurumu.KartTamirde)
        {
            Durum = newstatus;
        }
        else if (Durum == KartDurumu.KartTamirde && newstatus == KartDurumu.KartTamirOldu)
        {
            Durum = newstatus;

        }
        else if (Durum == KartDurumu.KartTamirOldu && newstatus == KartDurumu.KartSahibineGidiyor)
        {
            Durum = newstatus;


        }

        else
        {
            throw new Exception("Geçiş Yasak:");
        }
        Console.WriteLine("Kart Durumu: " + newstatus);
    }
}
