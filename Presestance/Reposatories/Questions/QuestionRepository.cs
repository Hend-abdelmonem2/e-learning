using Application.Question.Repos;
using Contract.Questions.Responses;
using Domain.Entities.Reviews;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Mapping.Questions;

namespace Persistence.Reposatories.Questions
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly ApplicationDbContext _context;

        public QuestionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Question>> GetByIdAsync(Guid id)
        {
            var question = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Course)
                .FirstOrDefaultAsync(q => q.Id == id);

            return question is null
                ? Result.Fail("Question not found")
                : Result.Ok(question);
        }

        public async Task<Result<IEnumerable<Question>>>GetByCourseIdAsync(Guid courseId)
        {
            var questions = await _context.Questions
                .Where(q => q.CourseId == courseId)
                .Include(q => q.User)
                .ToListAsync();

            return Result.Ok<IEnumerable<Question>>(questions);
        }

        public async Task<Result<IEnumerable<Question>>> GetByUserIdAsync(Guid userId)
        {
            var questions = await _context.Questions
                .Where(q => q.UserId == userId)
                .Include(q => q.Course)
                .ToListAsync();

            return Result.Ok<IEnumerable<Question>>(questions);
        }

        public async Task<Result<Question>>AddAsync(Question question)
        {
            try
            {
                await _context.Questions.AddAsync(question);
                await _context.SaveChangesAsync();
                return Result.Ok(question);
            }
            catch
            {
                return Result.Fail("Failed to add question");
            }
        }

        public async Task<Result> UpdateAsync(Question question)
        {
            try
            {
                _context.Questions.Update(question);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch
            {
                return Result.Fail("Failed to update question");
            }
        }

        public async Task<Result> DeleteAsync(Guid id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question is null)
                return Result.Fail("Question not found");

            try
            {
                _context.Questions.Remove(question);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch
            {
                return Result.Fail("Failed to delete question");
            }
        }
    }



}
