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
    public sealed class ServiceAccount : IServiceAccount
    {
        private readonly PfinanceManagementContext _context;
        public ServiceAccount(PfinanceManagementContext context)
        {
            this._context = context;
        }

        public async Task<Account> Create(Account entity)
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

        public async Task<IEnumerable<Account>> GetAllItems(string? name)
        {
            try
            {
                var entities = new List<Account>();

                Expression<Func<Account, bool>> predicate = null;

                if (!string.IsNullOrEmpty(name))
                {
                    predicate = (x => x.AccountNumber.Contains(name) || x.BankEntity.Name.Contains(name, StringComparison.InvariantCultureIgnoreCase) || x.AccountType.Contains(name, StringComparison.InvariantCultureIgnoreCase));
                }

                if (predicate != null)
                    entities = await Task.Run(() => this._context.Accounts.Where(predicate).ToListAsync());
                else
                    entities = await Task.Run(() => this._context.Accounts.ToListAsync());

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

        public async Task<Account> GetItem(int id)
        {
            try
            {
                var entity = await Task.Run(() => this._context.Accounts.FirstOrDefault(x => x.Id == id));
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

        public async Task<Account> Update(Account entity)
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
