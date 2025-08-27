using Application.Question.Commands.Models;
using Application.Question.Services;
using Contract.Questions.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/Question")]
    [Authorize]
   public sealed class QuestionsController:ControllerBase
    {
        private readonly IQuestionAppService _questionAppService;
        private readonly ILogger<QuestionsController> _logger;

        public QuestionsController(IQuestionAppService questionAppService, ILogger<QuestionsController> logger)
        {
            _questionAppService = questionAppService;
            _logger = logger;
        }

        /// <summary>
        /// create question
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateQuestionRequest request, CancellationToken cancellationToken)
        {
            var result = await _questionAppService.CreateAsync(request, cancellationToken);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Get question
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _questionAppService.GetByIdAsync(id, cancellationToken);

            if (result.IsFailed)
                return NotFound(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Get by courseId
        /// </summary>
        [HttpGet("course/{courseId:guid}")]
        public async Task<IActionResult> GetByCourseId(Guid courseId, CancellationToken cancellationToken)
        {
            var result = await _questionAppService.GetByCourseIdAsync(courseId, cancellationToken);

            if (result.IsFailed)
                return NotFound(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Get by UserId
        /// </summary>
        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetByUserId(Guid userId, CancellationToken cancellationToken)
        {
            var result = await _questionAppService.GetByUserIdAsync(userId, cancellationToken);

            if (result.IsFailed)
                return NotFound(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Update Question
        /// </summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateQuestionCommand command, CancellationToken cancellationToken)
        {
            if (id != command.QuestionId)
                return BadRequest("Id mismatch");

            var result = await _questionAppService.UpdateAsync(command, cancellationToken);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Delete Question
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _questionAppService.DeleteAsync(id, cancellationToken);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return NoContent();
        }
    }

}

