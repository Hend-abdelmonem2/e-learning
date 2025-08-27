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
    public sealed class GetQuestionsByUserIdQueryHandler
    : IRequestHandler<GetQuestionsByUserIdQuery, Result<IEnumerable<QuestionResponse>>>
    {
        private readonly IQuestionRepository _repository;
        private readonly ILogger<GetQuestionsByUserIdQueryHandler> _logger;

        public GetQuestionsByUserIdQueryHandler(
            IQuestionRepository repository,
            ILogger<GetQuestionsByUserIdQueryHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<QuestionResponse>>> Handle(GetQuestionsByUserIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching questions for User {UserId}", request.UserId);

                var questionsResult = await _repository.GetByUserIdAsync(request.UserId);
                if (questionsResult.IsFailed)
                {
                    _logger.LogWarning("Failed to fetch questions for User {UserId}. Errors: {Errors}",
                        request.UserId, string.Join(", ", questionsResult.Errors));
                    return Result.Fail(questionsResult.Errors);
                }

                var responses = questionsResult.Value.Select(q => q.ToResponse());
                   

                _logger.LogInformation("Successfully fetched {Count} questions for User {UserId}", responses.Count(), request.UserId);
                return Result.Ok(responses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while fetching questions for User {UserId}", request.UserId);
                return Result.Fail("An error occurred while fetching questions.");
            }
        }
    }
}
