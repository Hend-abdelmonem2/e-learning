using Application.Question.Commands.Models;
using Application.Question.Queries.Models;
using Application.Question.Repos;
using Application.Question.Services;
using Contract.Questions.Requests;
using Contract.Questions.Responses;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Question
{


    public class QuestionAppService:IQuestionAppService
    {
        private readonly ISender _sender;
        private readonly ILogger<QuestionAppService> _logger;

        public QuestionAppService(ISender sender, ILogger<QuestionAppService> logger)
        {
            _sender = sender;
            _logger = logger;
        }

        public async Task<Result<QuestionResponse>> CreateAsync(CreateQuestionRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("QuestionAppService: CreateAsync called with request: {@Request}", request);

            var command = new CreateQuestionCommand(request.CourseId, request.UserId, request.QuestionText);
            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogError("QuestionAppService: CreateAsync failed with errors: {@Errors}", result.Errors);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("QuestionAppService: Question created successfully for course {CourseId}", request.CourseId);
            return result;
        }

        public async Task<Result<QuestionResponse>> UpdateAsync(UpdateQuestionCommand command, CancellationToken cancellationToken)
        {
            _logger.LogInformation("QuestionAppService: UpdateAsync called with command: {@Command}", command);

            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogError("QuestionAppService: UpdateAsync failed with errors: {@Errors}", result.Errors);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("QuestionAppService: Question {QuestionId} updated successfully", command.QuestionId);
            return result;
        }

        public async Task<Result<IEnumerable<QuestionResponse>>> GetByCourseIdAsync(Guid courseId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("QuestionAppService: GetByCourseIdAsync called for courseId: {CourseId}", courseId);

            var query = new GetQuestionsByCourseIdQuery(courseId);
            var result = await _sender.Send(query, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning("QuestionAppService: No questions found for course {CourseId}", courseId);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("QuestionAppService: Found {Count} questions for course {CourseId}", result.Value.Count(), courseId);
            return result;
        }

        public async Task<Result<IEnumerable<QuestionResponse>>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("QuestionAppService: GetByUserIdAsync called for userId: {UserId}", userId);

            var query = new GetQuestionsByUserIdQuery(userId);
            var result = await _sender.Send(query, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning("QuestionAppService: No questions found for user {UserId}", userId);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("QuestionAppService: Found {Count} questions for user {UserId}", result.Value.Count(), userId);
            return result;
        }

        public async Task<Result> DeleteAsync(Guid questionId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("QuestionAppService: DeleteAsync called for questionId: {QuestionId}", questionId);

            var command = new DeleteQuestionCommand(questionId);
            var result = await _sender.Send(command, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogError("QuestionAppService: DeleteAsync failed with errors: {@Errors}", result.Errors);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("QuestionAppService: Question {QuestionId} deleted successfully", questionId);
            return result;
        }

        public async Task<Result<QuestionResponse>> GetByIdAsync(Guid questionId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("QuestionAppService: GetByIdAsync called for questionId: {QuestionId}", questionId);

            var query = new GetQuestionByIdQuery(questionId);
            var result = await _sender.Send(query, cancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning("QuestionAppService: No question found with id {QuestionId}", questionId);
                return Result.Fail(result.Errors);
            }

            _logger.LogInformation("QuestionAppService: Question {QuestionId} retrieved successfully", questionId);
            return result;
        }

    }
}


