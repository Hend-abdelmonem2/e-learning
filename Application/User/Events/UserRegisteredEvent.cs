using Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.events
{

	public sealed record UserRegisteredEvent(Guid Id, string Email) : DomainEventBase(Id);


}
