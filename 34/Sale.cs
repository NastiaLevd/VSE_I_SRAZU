namespace PharmacyRazorPages;

public class Sale
{
    public int Id { get; set; }
    public int MedicineId { get; set; }
    public int Count { get; set; }
    public DateTime Date { get; set; }

    public Medicine? Medicine { get; set; }
}
