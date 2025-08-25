using DomainShared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.User.Instructors
{
    public sealed class  ApplicationInstructor : AggregateRoot
    {
		private ApplicationInstructor(Guid id,string firstName, string lastName, string email, 
            string phoneNumber, string nationalNumber, string? experience, 
            InstructorStatus status, Guid UserId): base(id)
		{
			FirstName = firstName;
			LastName = lastName;
			Email = email;
			PhoneNumber = phoneNumber;
			NationalNumber = nationalNumber;
			Experience = experience;
			Status = status;
			CreatedAt = DateTime.UtcNow;
			AppUserId = UserId;
		}
        public static ApplicationInstructor Create(string firstName, string lastName, string email,
            string phoneNumber, string nationalNumber, string? experience,
            InstructorStatus status, Guid UserId)
        {
            return new ApplicationInstructor(Guid.NewGuid(), firstName, lastName, email,
                phoneNumber, nationalNumber, experience, status, UserId);
		}
		private ApplicationInstructor():base() { }
		

		public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Phone]
        public string PhoneNumber { get; set; } = null!;

        public string NationalNumber { get; set; } = null!;

        public string? Experience { get; set; }
        public InstructorStatus Status { get; set; } = InstructorStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [ForeignKey("AppUser")]
        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; } = null!;
    }
}
