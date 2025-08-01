using Application.common;
using Contract.User.Response;
using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.Queries
{
	public class GetUserPermissionsQuery : IRequest<Result<IEnumerable<UserPermissionDto>>>, ICachableQuery
	{
		public GetUserPermissionsQuery(Guid userid)
		{
			Userid = userid;
		}

		public Guid Userid { get; set; }
		public string CacheKey => $"GetUserPermissionsQuery_{Userid}";

		public bool UseCache =>  true;

		public TimeSpan SlidingExpiration => TimeSpan.FromMinutes(30);
	}
}
