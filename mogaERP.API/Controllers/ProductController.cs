using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Interfaces.ManufacturingModule;
using mogaERP.Domain.Wrappers;

namespace mogaERP.API.Controllers.ManufacturingModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : BaseApiController
    {
        private readonly IProductService _productService = productService;

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.GetAllAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id, CancellationToken cancellationToken)
        {
            var result = await _productService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
        {
            var result = await _productService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet("{productId:int}/bom")]
        public async Task<IActionResult> GetBillOfMaterials(int productId, CancellationToken cancellationToken)
        {
            var result = await _productService.GetBillOfMaterialsByProductIdAsync(productId, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{productId:int}/bom")]
        public async Task<IActionResult> UpdateBillOfMaterials(int productId, [FromBody] List<BillOfMaterialRequest> request, CancellationToken cancellationToken)
        {
            var result = await _productService.UpdateBillOfMaterialsAsync(productId, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
