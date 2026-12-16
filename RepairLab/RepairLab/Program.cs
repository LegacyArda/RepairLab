

var kart = new Kart();
kart.Id = 1;
kart.Marka = "Sick";
Console.WriteLine("Başlangıç;" + kart.Durum);

kart.ChangeStatus(KartDurumu.Tamirde); 
Console.WriteLine("İlk Durum: " + kart.Durum);

    try
{
    kart.ChangeStatus(KartDurumu.Gönderildi);
}
catch (Exception ex)
{
    Console.WriteLine("Hata; " + ex.Message);
}

Console.WriteLine("Program Devam Ediyor.");

enum KartDurumu
{
    Alındı,
    Tamirde,
    Hazır,
    Gönderildi,

}
class Kart
{
    public int Id { get; set; }
    public string Marka { get; set; } = "";

    public KartDurumu Durum { get; set; }

    public void ChangeStatus(KartDurumu newStatus)
    {
        if (Durum == KartDurumu.Alındı && newStatus == KartDurumu.Tamirde)
        {
            Durum = newStatus;
        }
       else if (Durum == KartDurumu.Tamirde && newStatus == KartDurumu.Hazır)
            {
            Durum = newStatus;
            }

        else if (Durum == KartDurumu.Hazır && newStatus==KartDurumu.Gönderildi)
        {
            Durum = newStatus;
        }
        else
        {
            throw new Exception("Bu geçiş yasak.");
        }
    }


}
