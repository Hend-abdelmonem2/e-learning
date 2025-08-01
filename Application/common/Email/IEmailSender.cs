using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.common.Email
{
	public interface IEmailSender
	{
		Task<Result> SendAsync(string to, string subject, string body);
	}
}
