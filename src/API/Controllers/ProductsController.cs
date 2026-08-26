using Application.DTOs;
using Application.Interfaces;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController, Route("api/v{version:apiVersion}/products"), ApiVersion("1.0")]
public sealed class ProductsController(IProductService service) : ControllerBase
{
 [HttpGet] public async Task<ActionResult<PagedResult<ProductResponse>>> Get([FromQuery] int page=1,[FromQuery] int pageSize=20,[FromQuery] string? search=null,CancellationToken ct=default){if(page<1||pageSize is <1 or >100)return BadRequest(new ProblemDetails{Title="Invalid pagination",Detail="pageSize must be between 1 and 100."});return Ok(await service.GetAsync(page,pageSize,search,ct));}
 [HttpGet("{id:int}")] public async Task<ActionResult<ProductResponse>> GetById(int id,CancellationToken ct){var p=await service.GetByIdAsync(id,ct);return p is null?NotFound():Ok(p);}
 [Authorize, HttpPost] public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest request,CancellationToken ct){var p=await service.CreateAsync(request,User.Identity?.Name??"system",ct);return CreatedAtAction(nameof(GetById),new{id=p.Id,version="1.0"},p);}
 [Authorize, HttpPut("{id:int}")] public async Task<ActionResult<ProductResponse>> Update(int id,UpdateProductRequest request,CancellationToken ct){var p=await service.UpdateAsync(id,request,User.Identity?.Name??"system",ct);return p is null?NotFound():Ok(p);}
 [Authorize, HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id,CancellationToken ct)=>await service.DeleteAsync(id,ct)?NoContent():NotFound();
}
