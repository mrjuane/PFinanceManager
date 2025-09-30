using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFinanceDLL.Models;
using PFinanceDLL.ServicesDAL;

namespace PFinanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase,IControllerBase<Invoice>
    {
        private readonly ILogger<InvoiceController> _logger;
        private readonly IServiceInvoice _service;
        public InvoiceController(ILogger<InvoiceController> logger, IServiceInvoice serviceInvoice)
        {
            this._logger = logger;
            this._service = serviceInvoice;
        }
        [HttpPost("Create")]
        public async Task<ActionResult<Invoice>> CreateEntity([FromBody] Invoice entity)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await this._service.Create(entity);

                if (result is null)
                {
                    return NotFound();
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteEntity(int id)
        {
            try
            {

                var result = await this._service.Delete(id);
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
        [HttpGet("GetAll")]
        public async Task<IEnumerable<Invoice>> GetAllEntity([FromQuery] string? search = null)
        {
            try
            {

                var result = await this._service.GetAllItems(search);
                return result;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Invoice>> GetEntity(int id)
        {
            try
            {

                if (id <= 0)
                {
                    BadRequest("Invalid Value");
                }

                var result = await this._service.GetItem(id);

                if (result is null)
                {
                    return NotFound();
                }
                return result;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
        [HttpPut("Update/{id}")]
        public async Task<ActionResult<Invoice>> UpdateEntity(int id, [FromBody] Invoice entity)
        {
            try
            {

                if (!ModelState.IsValid || id != entity.Id)
                {
                    return BadRequest(ModelState);
                }

                var result = await this._service.Update(entity);

                if (result is null)
                {
                    return NotFound();
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
    }
}
