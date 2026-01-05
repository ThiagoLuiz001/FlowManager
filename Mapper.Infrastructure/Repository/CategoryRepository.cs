using Mapper.Communication.Resources;
using Mapper.Domain.Models.Entities;
using Mapper.Domain.Models.Interfaces;
using Mapper.Exception.Exceptions;
using Mapper.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace Mapper.Infrastructure.Repository
{
    public class CategoryRepository : IRepository<Category>
    {
        private readonly MapperContext _context;
        public CategoryRepository(MapperContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Category entity)
        {
            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var obj = await _context.Categories.FindAsync(id);
                if (obj != null)
                {
                    _context.Categories.Remove(obj);
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateException ex)
            {
                throw new DbConCurrencyException(string.Format(ExceptionsResource.DB_ERROR,ex.Message));
            }
        }

        public async Task<bool> ExistAsync(int id)
        {
            return await _context.Categories.AnyAsync(x=>x.Id == id);
        }
        /// <summary>
        /// Não há implementação para este método no momento.
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<Category?> FindByInternalCodeAsync(string code)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        ///  Não há implementação para este método no momento.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<Category?> FindBySerialCodeAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(x=> x.Id == id);
        }

        public async Task UpdateAsync(Category entity)
        {
            var hasAny = await _context.Categories.AnyAsync(x => x.Id == entity.Id);
            if (!hasAny)
            {
                throw new NotFoundException(string.Format(ExceptionsResource.ID_NOT_FOUND, entity.Id,"Categorys"));
            }
            try
            {
                _context.Update(entity);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new DbConCurrencyException(string.Format(ExceptionsResource.DB_ERROR,ex.Message));
            }
        }
    }
}
