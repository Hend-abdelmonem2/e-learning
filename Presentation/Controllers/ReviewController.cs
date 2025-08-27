using Application.Review.Commands.Models;
using Application.Review.Services;
using Contract.Reviews.Requests;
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
    [Route("api/Review")]
    [Authorize]
    public sealed class ReviewController:ControllerBase
    {
        private readonly IReviewAppService _reviewAppService;

        public ReviewController(IReviewAppService reviewAppService)
        {
            _reviewAppService = reviewAppService;
        }

        /// <summary>
        /// Create a new review
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateReviewRequest request, CancellationToken cancellationToken)
        {
            var result = await _reviewAppService.CreateAsync(request, cancellationToken);
            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Get all reviews for a course
        /// </summary>
        [HttpGet("course/{courseId:guid}")]
        public async Task<IActionResult> GetByCourse(Guid courseId, CancellationToken cancellationToken)
        {
            var result = await _reviewAppService.GetByCourseIdAsync(courseId, cancellationToken);
            if (result.IsFailed)
                return NotFound(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Update review
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateReviewCommand command, CancellationToken cancellationToken)
        {
            var result = await _reviewAppService.UpdateAsync(command, cancellationToken);
            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        /// <summary>
        /// Get average rating for a course
        /// </summary>
        [HttpGet("course/{courseId:guid}/average")]
        public async Task<IActionResult> GetAverageRating(Guid courseId, CancellationToken cancellationToken)
        {
            var result = await _reviewAppService.GetAverageRatingAsync(courseId, cancellationToken);
            if (result.IsFailed)
                return NotFound(result.Errors);

            return Ok(new { CourseId = courseId, AverageRating = result.Value });
        }
    }
}

