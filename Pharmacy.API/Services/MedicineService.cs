public class MedicineService : IMedicineService
{
    private readonly DataStore _store;
    public MedicineService(DataStore store){_store=store;}

    public List<Medicine> GetAll(string? search)
    {
        var data = _store.Medicines;
        if(!string.IsNullOrWhiteSpace(search))
            data = data.Where(x=>x.FullName.ToLower().Contains(search.ToLower())).ToList();
        return data;
    }

    public Medicine Add(MedicineDto dto)
    {
        var nextId = _store.Medicines.Count == 0 ? 1 : _store.Medicines.Max(x=>x.Id)+1;
        var m = new Medicine{
            Id = nextId,
            FullName = dto.FullName,
            Notes = dto.Notes,
            ExpiryDate = dto.ExpiryDate,
            Quantity = dto.Quantity,
            Price = dto.Price,
            Brand = dto.Brand
        };
        _store.Medicines.Add(m);
        return m;
    }

    public bool Delete(int id)
    {
        var m = _store.Medicines.FirstOrDefault(x=>x.Id==id);
        if(m==null) return false;
        _store.Medicines.Remove(m);
        return true;
    }
}
