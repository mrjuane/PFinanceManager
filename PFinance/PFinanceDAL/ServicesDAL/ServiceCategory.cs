using Microsoft.EntityFrameworkCore;
using PFinanceDLL.Context;
using PFinanceDLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PFinanceDLL.ServicesDAL
{
    public sealed class ServiceCategory : IServiceCategory
    {
        private readonly PfinanceManagementContext _context;
        public ServiceCategory(PfinanceManagementContext context)
        {

            this._context = context;

        }
        public async Task<Category> Create(Category entity)
        {
            try
            {
                this._context.Add(entity);
                await this._context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var entity = await this.GetItem(id);
                if (entity is not null)
                {
                    this._context.Remove(entity);
                    await this._context.SaveChangesAsync(true);
                    return true;

                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<IEnumerable<Category>> GetAllItems(string? name)
        {
            try
            {
                var entities = new List<Category>();

                Expression<Func<Category, bool>> predicate = null;

                if (!string.IsNullOrEmpty(name))
                {
                    predicate = (x => x.Name.Contains(name, StringComparison.InvariantCultureIgnoreCase));
                }

                if (predicate != null)
                    entities = await Task.Run(() => this._context.Categories.Where(predicate).ToListAsync());
                else
                    entities = await Task.Run(() => this._context.Categories.ToListAsync());

                if (entities != null)
                {
                    return entities;
                }
                throw new Exception($"Information {name} Not Found..");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Category> GetItem(int id)
        {
            try
            {
                var entity = await Task.Run(() => this._context.Categories.FirstOrDefault(x => x.Id == id));
                if (entity is not null)
                {
                    return entity;
                }
                throw new Exception($"Information {id} Not Found..");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Category> Update(Category entity)
        {
            try
            {
                if (entity is not null)
                {
                    this._context.Update(entity);
                    await this._context.SaveChangesAsync(true);
                    return entity;

                }
                throw new Exception($"Error on Save..");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
