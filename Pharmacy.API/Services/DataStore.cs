public class DataStore
{
    public List<Medicine> Medicines { get; set; } = new()
    {
        new Medicine{Id=1,FullName="Paracetamol 500mg",Notes = "A pain reliever (analgesic) and fever reducer (antipyretic)\nCommonly used for mild to moderate pain and fever\nAlso known as acetaminophen",ExpiryDate=DateTime.Now.AddDays(20),Quantity=50,Price=25.5m,Brand="ABC Pharma"},
        new Medicine{Id=2,FullName="Amoxicillin 250mg",Notes = "Amoxicillin 250 mg is a penicillin-type antibiotic used to treat bacterial infections like throat, ear, urinary, and respiratory infections.",ExpiryDate=DateTime.Now.AddMonths(6),Quantity=5,Price=120m,Brand="HealthCare Ltd"},
        new Medicine{Id=3,FullName="Vitamin C Tablets",Notes = "Vitamin C tablets are dietary supplements used to boost immunity, improve skin health, and support wound healing.",ExpiryDate=DateTime.Now.AddMonths(12),Quantity=100,Price=80m,Brand="Wellness Corp"}
    };
    public List<Sale> Sales { get; set; } = new();
}
