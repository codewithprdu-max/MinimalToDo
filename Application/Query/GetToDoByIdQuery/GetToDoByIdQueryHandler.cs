using Domain.Entities;
using Domain.Results;
using Infrastructure.MongoDataAccess;
using MediatR;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Query.GetToDoByIdQuery
{
    public class GetToDoByIdQueryHandler : IRequestHandler<GetToDoByIdQuery, Result<ToDo>>
    {
        private readonly IMongoCollection<ToDo> _collection;
        public GetToDoByIdQueryHandler(IMongoDatabase database)
        {
            _collection = database.GetCollection<ToDo>(nameof(ToDo));
        }

        public Task<Result<ToDo>> Handle(GetToDoByIdQuery request, CancellationToken cancellationToken)
        {
          return  _collection.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}
