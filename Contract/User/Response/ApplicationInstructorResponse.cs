using DomainShared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.User.Response
{
    public class ApplicationInstructorResponse
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public InstructorStatus Status { get; set; }
    }
}
