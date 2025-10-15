using Stock_Management_CodeFirst_CRUD.Models;

namespace Stock_Management_CodeFirst_CRUD.Repositories
{
    public interface IPeripheralRepository
    {
        Task<IEnumerable<Peripheral>> GetAll();
        Task<Peripheral> GetById(int id);
        Task Add(Peripheral peripheral);
        Task Update(Peripheral peripheral);
        Task Delete(int id);

    }
}
