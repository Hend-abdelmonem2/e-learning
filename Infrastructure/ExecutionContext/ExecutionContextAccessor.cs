using Application.common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


namespace Infrastructure.ExecutionContext
{
	public class ExecutionContextAccessor : IExecutionContextAccessor
	{
		private readonly IHttpContextAccessor httpContextAccessor;

		public ExecutionContextAccessor(IHttpContextAccessor httpContextAccessor)
		{
			this.httpContextAccessor = httpContextAccessor;
		}

		public Guid UserId
		{
			get
			{
				if(httpContextAccessor.
					HttpContext.
					User.
					Claims.
					SingleOrDefault(x=>x.Type== ClaimTypes.NameIdentifier)?.Value!=null)
				{
					return Guid.Parse(httpContextAccessor
						.HttpContext.
						User.
						Claims.
						SingleOrDefault(x => x.Type == ClaimTypes.NameIdentifier).Value);
				}
				throw new ApplicationException("User context is not available");
			}
		}

		public Guid CorrelationId
		{
			get
			{
				if(IsAvailable && httpContextAccessor.HttpContext.Request.Headers.Keys.Any(x=>x==CorrelationMiddleware.CorrelationIdHeaderkey))
				{
					return Guid.Parse(httpContextAccessor.HttpContext.Request.Headers[CorrelationMiddleware.CorrelationIdHeaderkey]);
				}
				throw new ApplicationException("Http context and correlation id is not available");
			}
		}

		public bool IsAvailable => httpContextAccessor.HttpContext != null;
	}
}
