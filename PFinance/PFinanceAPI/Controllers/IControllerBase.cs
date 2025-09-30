using Microsoft.AspNetCore.Mvc;

namespace PFinanceAPI.Controllers
{
    public interface IControllerBase<T>
    {
        Task<ActionResult<T>> CreateEntity([FromBody] T entity);
        Task<IActionResult> DeleteEntity(int id);
        Task<IEnumerable<T>> GetAllEntity([FromQuery] string? search = null);
        Task<ActionResult<T>> GetEntity(int id);
        Task<ActionResult<T>> UpdateEntity(int id, [FromBody] T entity);
    }
}
