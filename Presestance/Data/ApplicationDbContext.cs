using Domain.Entities.Courses;
using Domain.Entities.Quizzes;
using Domain.Entities.Review;
using Domain.Entities.Transactions;
using Domain.Entities.User;
using Domain.Entities.User.Students;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data
{
	public class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		//Autho Entities
		public DbSet<RefreshToken> RefreshTokens { get; set; } = default!;
		public DbSet<EmailVerification> EmailVerifications { get; set; } = default!;
		public DbSet<BlacklistEntry> BlacklistEntries { get; set; } = default!;

		//Coures Entities
		public DbSet<Course> Courses { get; set; } = default!;
		public DbSet<MyCourse> MyCourses { get; set; } = default!;
		public DbSet<Chapter> Chapters { get; set; } = default!;
		public DbSet<Certificate> Certificates { get; set; } = default!;

		//Quizes Entities
		public DbSet<Quiz> Quizzes { get; set; } = default!;
		public DbSet<Assignment> Assignments { get; set; } = default!;

		public DbSet<QuizCategory>  QuizCategories { get; set; } = default!;
		public DbSet<QuizQuestion>  QuizQuestions { get; set; } = default!;

		//Review Entities
		public DbSet<Question>  Questions { get; set; } = default!;
		public DbSet<Review>  Reviews { get; set; } = default!;

		//Transactions Entities
		public DbSet<Transaction>  Transactions { get; set; } = default!;
		public DbSet<InstructorEarning>  InstructorEarnings { get; set; } = default!;

		//Student Entities
		public DbSet<StudentProgress>  StudentProgresses { get; set; } = default!;
		public DbSet<StudentQuizAttempt>   StudentQuizAttempts { get; set; } = default!;
		public DbSet<StudentSubmission>  StudentSubmissions { get; set; } = default!;



		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);
			builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
		}
	}
	

}
