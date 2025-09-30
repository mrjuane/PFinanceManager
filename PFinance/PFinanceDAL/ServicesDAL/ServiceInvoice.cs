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
    public sealed class ServiceInvoice : IServiceInvoice
    {
        private readonly PfinanceManagementContext _context;
        
        public ServiceInvoice(PfinanceManagementContext context)
        {
            this._context = context;
        }

        public async Task<Invoice> Create(Invoice entity)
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

        public async Task<IEnumerable<Invoice>> GetAllItems(string? name)
        {
            try
            {
                var entities = new List<Invoice>();

                Expression<Func<Invoice, bool>> predicate = null;

                if (!string.IsNullOrEmpty(name))
                {
                    predicate = (x => x.Place.Contains(name, StringComparison.InvariantCultureIgnoreCase) || x.InvoiceNumber.Contains(name, StringComparison.InvariantCultureIgnoreCase));
                }

                if (predicate != null)
                    entities = await Task.Run(() => this._context.Invoices.Where(predicate).ToListAsync());
                else
                    entities = await Task.Run(() => this._context.Invoices.ToListAsync());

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

        public async Task<Invoice> GetItem(int id)
        {
            try
            {
                var entity = await Task.Run(() => this._context.Invoices.FirstOrDefault(x => x.Id == id));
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

        public async Task<Invoice> Update(Invoice entity)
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
