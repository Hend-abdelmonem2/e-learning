using Application.Mapping.Questions;
using Application.Question.Queries.Models;
using Application.Question.Repos;
using Contract.Questions.Responses;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question.Queries.Handlers
{
    public sealed class GetQuestionsByCourseIdQueryHandler
    : IRequestHandler<GetQuestionsByCourseIdQuery, Result<IEnumerable<QuestionResponse>>>
    {
        private readonly IQuestionRepository _repository;
        private readonly ILogger<GetQuestionsByCourseIdQueryHandler> _logger;

        public GetQuestionsByCourseIdQueryHandler(
            IQuestionRepository repository,
            ILogger<GetQuestionsByCourseIdQueryHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<QuestionResponse>>> Handle(GetQuestionsByCourseIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching questions for Course {CourseId}", request.CourseId);

                var questionsResult = await _repository.GetByCourseIdAsync(request.CourseId);
                if (questionsResult.IsFailed)
                {
                    _logger.LogWarning("Failed to fetch questions for Course {CourseId}. Errors: {Errors}",
                        request.CourseId, string.Join(", ", questionsResult.Errors));
                    return Result.Fail(questionsResult.Errors);
                }

                var responses = questionsResult.Value.Select(q => q.ToResponse());
              


                _logger.LogInformation("Successfully fetched {Count} questions for Course {CourseId}", responses.Count(), request.CourseId);
                return Result.Ok(responses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while fetching questions for Course {CourseId}", request.CourseId);
                return Result.Fail("An error occurred while fetching questions.");
            }
        }
    }
}
