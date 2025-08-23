using Application.Quizzes.Abstraction;
using Contract.QuizCategories.Request;
using Contract.QuizCategories.Response;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/quiz-categories")]
    public sealed class QuizCategoriesController : ControllerBase
    {
        private readonly IQuizCategoryAppService _quizCategoryAppService;

        public QuizCategoriesController(IQuizCategoryAppService quizCategoryAppService)
        {
            _quizCategoryAppService = quizCategoryAppService;
        }

        [HttpGet]
        public async Task<ActionResult<QuizCategoryResponse[]>> List(CancellationToken cancellationToken)
        {
            return await _quizCategoryAppService.ListAsync(cancellationToken);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<QuizCategoryResponse>> Get(Guid id, CancellationToken cancellationToken)
        {
            var category = await _quizCategoryAppService.GetAsync(id, cancellationToken);
            if (category is null)
            {
                return NotFound();
            }
            return category;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] QuizCategoryRequest request, CancellationToken cancellationToken)
        {
            var result = await _quizCategoryAppService.CreateAsync(request, cancellationToken);
            if (result.IsFailed)
            {
                if (result.HasError<NotFoundError>())
                {
                    return NotFound();
                }
                return BadRequest(result.Errors);
            }
      
            var createdCategory = ((dynamic)result).Value;
            return CreatedAtAction(nameof(Get), new { id = createdCategory.Id }, createdCategory);
        }

        [HttpPatch("{id:guid}")]
        public async Task<ActionResult<QuizCategoryResponse>> Update(Guid id, [FromBody] QuizCategoryRequest request, CancellationToken cancellationToken)
        {
            var result = await _quizCategoryAppService.UpdateAsync(id, request, cancellationToken);
            if (result.IsFailed)
            {
                if (result.HasError<NotFoundError>())
                {
                    return NotFound();
                }
                return BadRequest(result.Errors);
            }
            
            return Ok();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                await _quizCategoryAppService.DeleteAsync(id, cancellationToken);
            }
            catch (Exception ex)
            {
                if (ex is NotFoundError)
                {
                    return NotFound();
                }
                return BadRequest(ex.Message);
            }
            return NoContent();
        }
    }
}
