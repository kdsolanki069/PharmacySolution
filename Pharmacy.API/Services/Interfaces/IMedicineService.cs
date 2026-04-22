public interface IMedicineService
{
    List<Medicine> GetAll(string? search);
    Medicine Add(MedicineDto dto);
    bool Delete(int id);
}
