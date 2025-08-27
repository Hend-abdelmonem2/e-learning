using Application.Question.Commands.Models;
using Application.Question.Repos;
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
    public sealed class DeleteQuestionCommandHandler
    : IRequestHandler<DeleteQuestionCommand, Result>
    {
        private readonly IQuestionRepository _repository;
        private readonly ILogger<DeleteQuestionCommandHandler> _logger;

        public DeleteQuestionCommandHandler(
            IQuestionRepository repository,
            ILogger<DeleteQuestionCommandHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result> Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Attempting to delete Question {QuestionId}", request.QuestionId);

                var result = await _repository.DeleteAsync(request.QuestionId);
                if (result.IsFailed)
                {
                    _logger.LogWarning("Failed to delete Question {QuestionId}. Errors: {Errors}",
                        request.QuestionId, string.Join(", ", result.Errors));
                    return Result.Fail(result.Errors);
                }

                _logger.LogInformation("Successfully deleted Question {QuestionId}", request.QuestionId);
                return Result.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while deleting Question {QuestionId}", request.QuestionId);
                return Result.Fail("An error occurred while deleting the question.");
            }
        }
    }
}
