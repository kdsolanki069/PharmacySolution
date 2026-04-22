public class SalesService : ISalesService
{
    private readonly DataStore _store;
    public SalesService(DataStore store){_store=store;}

    public string Sell(int id,int qty)
    {
        var m=_store.Medicines.FirstOrDefault(x=>x.Id==id);
        if(m==null) return "Medicine not found";
        if(qty<=0) return "Invalid quantity";
        if(m.Quantity<qty) return "Insufficient stock";

        m.Quantity-=qty;
        _store.Sales.Add(new Sale{
            SaleId=_store.Sales.Count+1,
            MedicineId=id,
            QuantitySold=qty,
            TotalPrice=m.Price*qty,
            SaleDate=DateTime.Now
        });
        return "Success";
    }
}
