using Application.Mapping.Reviews;
using Application.Review.Repos;
using Contract.Reviews.Response;
using FluentResults;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Reposatories.Review
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly ApplicationDbContext _context;

        public ReviewRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result> AddAsync(Domain.Entities.Reviews.Review review)
        {
            try
            {
                await _context.Reviews.AddAsync(review);
                await _context.SaveChangesAsync();
                return Result.Ok();
            }
            catch (Exception)
            {
                return Result.Fail("Failed to add review");
            }
        }

        public async Task<Result<IEnumerable<Domain.Entities.Reviews.Review>>> GetByCourseIdAsync(Guid courseId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Where(r => r.CourseId == courseId)
                .ToListAsync();

            if (reviews.Count == 0)
            {
                return Result.Fail("No reviews found");
            }

            return Result.Ok<IEnumerable<Domain.Entities.Reviews.Review>>(reviews);
        }

        public async Task<Result<double>> GetAverageRatingAsync(Guid courseId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.CourseId == courseId)
                .ToListAsync();

            if (reviews.Count == 0)
            {
                return Result.Fail("No reviews found");
            }

            var average = reviews.Average(r => r.Rating);
            return Result.Ok(average);
        }


        public async Task<Result<Domain.Entities.Reviews.Review>> GetByIdAsync(Guid reviewId)
        {
            try
            {
                var review = await _context.Reviews
                    .Include(r => r.User) 
                    .FirstOrDefaultAsync(r => r.Id == reviewId);

                if (review == null)
                {
                    return Result.Fail("Review not found");
                }

                return Result.Ok(review);
            }
            catch (Exception ex)
            {
                return Result.Fail($"Failed to retrieve review: {ex.Message}");
            }
        }

        public async Task<Result<Domain.Entities.Reviews.Review>> UpdateAsync(Domain.Entities.Reviews.Review review)
        {
            try
            {
                _context.Reviews.Update(review);
                await _context.SaveChangesAsync();
                return Result.Ok(review);
            }
            catch (Exception ex)
            {
                return Result.Fail($"Failed to update review: {ex.Message}");
            }
        }


    }



}
