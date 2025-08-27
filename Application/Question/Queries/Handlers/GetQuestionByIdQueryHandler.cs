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
    public sealed class GetQuestionByIdQueryHandler
    : IRequestHandler<GetQuestionByIdQuery, Result<QuestionResponse>>
    {
        private readonly IQuestionRepository _repository;
        private readonly ILogger<GetQuestionByIdQueryHandler> _logger;

        public GetQuestionByIdQueryHandler(
            IQuestionRepository repository,
            ILogger<GetQuestionByIdQueryHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<QuestionResponse>> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching Question {QuestionId}", request.QuestionId);

                var questionResult = await _repository.GetByIdAsync(request.QuestionId);
                if (questionResult.IsFailed || questionResult.Value is null)
                {
                    _logger.LogWarning("Question {QuestionId} not found", request.QuestionId);
                    return Result.Fail("Question not found");
                }

                var question = questionResult.Value;
                var response = question.ToResponse();

                _logger.LogInformation("Successfully fetched Question {QuestionId}", request.QuestionId);
                return Result.Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while fetching Question {QuestionId}", request.QuestionId);
                return Result.Fail("An error occurred while fetching the question.");
            }
        }
    }
}
