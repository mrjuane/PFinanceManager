using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFinanceDLL.Models;
using PFinanceDLL.ServicesDAL;

namespace PFinanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BEntityController : ControllerBase, IControllerBase<Bentity>
    {
        private readonly ILogger<BEntityController> _logger;
        private readonly IServiceBEntity _service;
        public BEntityController(ILogger<BEntityController> logger, IServiceBEntity serviceBentity)
        {
            this._logger = logger;
            this._service = serviceBentity;
        }
        [HttpPost("Create")]
        public async Task<ActionResult<Bentity>> CreateEntity([FromBody] Bentity entity)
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
        public async Task<IEnumerable<Bentity>> GetAllEntity([FromQuery] string? search = null)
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
        public async Task<ActionResult<Bentity>> GetEntity(int id)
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
        public async Task<ActionResult<Bentity>> UpdateEntity(int id, [FromBody] Bentity entity)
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
