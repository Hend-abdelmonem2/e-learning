using Application.Mapping.Questions;
using Application.Question.Commands.Models;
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

namespace Application.Question.Commands.Handlers
{
    public sealed class UpdateQuestionCommandHandler
     : IRequestHandler<UpdateQuestionCommand, Result<QuestionResponse>>
    {
        private readonly IQuestionRepository _repository;
        private readonly ILogger<UpdateQuestionCommandHandler> _logger;

        public UpdateQuestionCommandHandler(
            IQuestionRepository repository,
            ILogger<UpdateQuestionCommandHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<QuestionResponse>> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Updating Question {QuestionId}", request.QuestionId);

                var questionResult = await _repository.GetByIdAsync(request.QuestionId);
                if (questionResult.IsFailed || questionResult.Value is null)
                {
                    _logger.LogWarning("Question {QuestionId} not found for update", request.QuestionId);
                    return Result.Fail("Question not found");
                }

                var question = questionResult.Value;
                question.QuestionText = request.QuestionText;

                var result = await _repository.UpdateAsync(question);
                if (result.IsFailed)
                {
                    _logger.LogWarning("Failed to update Question {QuestionId}. Errors: {Errors}",
                        request.QuestionId, string.Join(", ", result.Errors));
                    return Result.Fail(result.Errors);
                }
                var response = question.ToResponse();

                _logger.LogInformation("Successfully updated Question {QuestionId}", request.QuestionId);
                return Result.Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while updating Question {QuestionId}", request.QuestionId);
                return Result.Fail("An error occurred while updating the question.");
            }
        }
    }
}
