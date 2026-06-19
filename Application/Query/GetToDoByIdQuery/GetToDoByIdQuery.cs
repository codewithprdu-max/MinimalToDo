using Domain.Entities;
using Domain.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Query.GetToDoByIdQuery
{
    public record GetToDoByIdQuery(string Id) : IRequest<Result<ToDo>>;
    
}
