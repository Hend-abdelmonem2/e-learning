using Application.Mapping.Questions;
using Application.Question.Commands.Models;
using Application.Question.Repos;
using Contract.Questions.Responses;
using DomainShared.Questions;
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
    public sealed class CreateQuestionCommandHandler
     : IRequestHandler<CreateQuestionCommand, Result<QuestionResponse>>
    {
        private readonly IQuestionRepository _repository;
        private readonly ILogger<CreateQuestionCommandHandler> _logger;

        public CreateQuestionCommandHandler(
            IQuestionRepository repository,
            ILogger<CreateQuestionCommandHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Result<QuestionResponse>> Handle(
            CreateQuestionCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Starting CreateQuestionCommand for CourseId: {CourseId}, UserId: {UserId}",
                    request.CourseId, request.UserId);

                var question = new Domain.Entities.Reviews.Question
                {
                    CourseId = request.CourseId,
                    UserId = request.UserId,
                    QuestionText = request.QuestionText,
                    CreatedAt = DateTime.UtcNow,
                    Status = QuestionStatus.Pending
                };

                var result = await _repository.AddAsync(question);

                if (result.IsFailed)
                {
                    _logger.LogWarning("Failed to create question for CourseId {CourseId}, UserId {UserId}. Errors: {Errors}",
                        request.CourseId, request.UserId, string.Join(", ", result.Errors));
                    return Result.Fail(result.Errors);
                }

                _logger.LogInformation("Successfully created Question with Id: {QuestionId}", question.Id);

                var response = question.ToResponse();

                return Result.Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while creating question for CourseId {CourseId}, UserId {UserId}",
                    request.CourseId, request.UserId);
                return Result.Fail("An error occurred while creating the question.");
            }
        }
    }
}
