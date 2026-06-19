using Domain.Entities;
using Domain.Results;
using MediatR;

namespace Application.Query.GetToDoQuery
{
    public record GetToDoQuery:IRequest<Result<List<ToDo>>>;
}
