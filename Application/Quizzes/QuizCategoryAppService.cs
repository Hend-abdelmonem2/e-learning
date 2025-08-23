using Application.Quizzes.Abstraction;
using Application.Quizzes.Commands.Quizzes.QuizCategory;
using Application.Quizzes.Extensions;
using Application.Quizzes.Queres.Quizzes.QuizCategory;
using Contract.QuizCategories.Request;
using Contract.QuizCategories.Response;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Quizzes
{
    public sealed class QuizCategoryAppService : IQuizCategoryAppService
    {
        private readonly ISender _sender; private readonly ILogger _logger;

        public QuizCategoryAppService(ISender sender, ILogger<QuizCategoryAppService> logger)
        {
            _sender = sender;
            _logger = logger;
        }

        public async Task<Result> CreateAsync(QuizCategoryRequest request, CancellationToken cancellationToken = default)
        {
            var command = new CreateQuizCategoryCommand(
             request.Name,
             request.Description);

            var result = await _sender.Send(command, cancellationToken);
            if (result.IsFailed)
            {
                return Result.Fail(result.Errors);
            }
            return Result.Ok();
        }


        public async Task<QuizCategoryResponse?> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var category = await _sender.Send(new GetQuizCategoryQuery(id), cancellationToken);
            return category?.ToResponse();
        }

        public async Task<QuizCategoryResponse[]> ListAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _sender.Send(new ListQuizCategoriesQuery(), cancellationToken);
            return categories.Select(c => c.ToResponse()).ToArray();
        }

        public async Task<Result> UpdateAsync(Guid id, QuizCategoryRequest request, CancellationToken cancellationToken = default)
        {
            var command = new UpdateQuizCategoryCommand
            {
                Name = request.Name,
                Description = request.Description
            };

            var result = await _sender.Send(command, cancellationToken);
            if (result.IsFailed)
            {
                return Result.Fail(result.Errors);
            }
            return Result.Ok();
        }

        async Task IQuizCategoryAppService.DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new DeleteQuizCategoryCommand(id), cancellationToken);
            if (result.IsFailed)
            {
                _logger.LogWarning("Failed to delete quiz category '{id}': {errors}", id, result.Errors);
                return;
            }
            _logger.LogInformation("The quiz category '{id}' has been deleted.", id);
        }
    }
}