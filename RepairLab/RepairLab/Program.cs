var order = new RepairOrder();
order.Id = 1;
order.DeviceName = "SICK Sensör";

Console.WriteLine("Başlangıç durumu: " + order.Status);

order.ChangeStatus(RepairStatus.InRepair);
Console.WriteLine("Yeni durum: " + order.Status);


try
{
    order.ChangeStatus(RepairStatus.Delivered);
}
catch (Exception ex)
{
    Console.WriteLine("Hata: " + ex.Message);
}

enum RepairStatus
{
    Received,
    InRepair,
    Done,
    Delivered,

}

class RepairOrder
{
    public int Id { get; set; }

    public string DeviceName { get; set; } = "";
    public RepairStatus Status { get; set; }
    public Priority Priority { get; set; }
        
        public void ChangeStatus(RepairStatus newStatus)
    {
        if (Status == RepairStatus.Received && newStatus == RepairStatus.InRepair)
        {
            Status = newStatus;
        }
        else if (Status == RepairStatus.InRepair && newStatus == RepairStatus.Done)
        {
            Status = newStatus;
        }
       else if (Status == RepairStatus.Done && newStatus == RepairStatus.Delivered)
        {
            Status = newStatus;
        }
       else 
        {
            throw new Exception("Bu geçiş yasak.");
        }

    }
}

    enum Priority
{
    High,
    Medium,
    Low,
}
