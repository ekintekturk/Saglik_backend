using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Core.DataAccess.EntityFramework
{
    public class EfEntityRepositoryBase<TEntity,TContext>:IEntityRepository<TEntity>

       where TEntity : class, new()
        where TContext:DbContext
    {
        private readonly TContext _context;
        public EfEntityRepositoryBase(TContext context) 
        {
             _context = context;        
        }
        public async Task AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TEntity entity)
        {
            // isdeleted i reflection ile bulup true yapınca softdelete yapmış oluyoruz

            var propertyInfo = entity.GetType().GetProperty("IsDeleted");
            if(propertyInfo != null&&propertyInfo.PropertyType== typeof(bool))
            {
                propertyInfo.SetValue(entity, true);
                _context.Set<TEntity>().Update(entity);
            }
            else
            {
                // eğer isdeleted yoksa hard delete yapmak için 
                _context.Set<TEntity>().Remove(entity);
            }
            await _context.SaveChangesAsync();
        }

        public async Task<TEntity>GetAsync(Expression<Func<TEntity,bool>>filter)
        {
            return await _context.Set<TEntity>().SingleOrDefaultAsync(filter);
        }
        public async Task<List<TEntity>>GetAllAsync(Expression<Func<TEntity,bool>>filter = null)
        {
            return filter == null
                ?await _context.Set<TEntity>().ToListAsync()
                :await _context.Set<TEntity>().Where(filter).ToListAsync();
        }
        public async Task UpdateAsync(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
            await _context.SaveChangesAsync();
        }

     

    }
}
