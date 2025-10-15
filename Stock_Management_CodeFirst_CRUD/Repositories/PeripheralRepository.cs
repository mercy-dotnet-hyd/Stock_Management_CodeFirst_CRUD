using Microsoft.EntityFrameworkCore;
using Stock_Management_CodeFirst_CRUD.Models;

namespace Stock_Management_CodeFirst_CRUD.Repositories
{
    public class PeripheralRepository : IPeripheralRepository
    {
        private readonly AppDbContext _context;
        public PeripheralRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Peripheral peripheral)
        {
            await _context.Peripherals.AddAsync(peripheral);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var peripheral=await _context.Peripherals.FindAsync(id);
            if (peripheral != null)
            {
                _context.Peripherals.Remove(peripheral);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Peripheral>> GetAll()
        {
            return await _context.Peripherals.ToListAsync();
        }

        public async Task<Peripheral> GetById(int id)
        {
            return await _context.Peripherals.FindAsync(id);
        }

        public async Task Update(Peripheral peripheral)
        {
            
               _context.Peripherals.Update(peripheral);
               await _context.SaveChangesAsync();
            

        }
    }
}
