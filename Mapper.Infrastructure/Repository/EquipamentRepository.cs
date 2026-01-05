using Mapper.Domain.Models.Entities;
using Mapper.Domain.Models.Interfaces;
using Mapper.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;
using Mapper.Exception.Exceptions;
using Mapper.Communication.Resources;

namespace Mapper.Infrastructure.Repository
{
    public class EquipamentRepository : IRepository<Equipament>
    {
        private readonly MapperContext _context;
        public EquipamentRepository(MapperContext context) 
        {
            _context = context;
        }

        public async Task CreateAsync(Equipament entity)
        {
            _context.Equipaments.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var obj = await _context.Equipaments.FindAsync(id);
                if (obj != null)
                {
                    _context.Equipaments.Remove(obj);
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateException ex)
            {
                throw new DbConCurrencyException(string.Format(ExceptionsResource.DB_ERROR, ex.Message));
            }

        }

        public async Task<bool> ExistAsync(int id)
        {
            return await _context.Equipaments.AnyAsync(x => x.Id == id);
        }

        public async Task<Equipament?> FindByInternalCodeAsync(string code)
        {
            return await _context.Equipaments.Include(x => x.Category).FirstOrDefaultAsync(x => x.InternalCode == code);
        }

        public async Task<Equipament?> FindBySerialCodeAsync(Guid id)
        {
            return await _context.Equipaments.Include(x=> x.Category).FirstOrDefaultAsync(x=> x.SerialCode == id);
        }

        public async Task<List<Equipament>> GetAllAsync()
        {
            return await _context.Equipaments.ToListAsync();
        }

        public async Task<Equipament?> GetByIdAsync(int id)
        {
            return await _context.Equipaments.Include(x=>x.Category).FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task UpdateAsync(Equipament entity)
        {
            var any = _context.Equipaments.Any(x => x.Id == entity.Id);
            if (!any)
                throw new NotFoundException(string.Format(ExceptionsResource.ID_NOT_FOUND, nameof(Equipament), entity.Id,"Equípaments"));
            try
            {
                _context.Update(entity);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new DbConCurrencyException(string.Format(ExceptionsResource.DB_ERROR, ex.Message));
            }


        }
    }
}
