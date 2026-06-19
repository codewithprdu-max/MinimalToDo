using Application.Commands.AddOrUpdateToDoCommand;
using Application.Commands.DeleteToDoCommand;
using Application.Query.GetToDoQuery;
using Domain.Entities;
using MongoDB.Driver;
using Presentation.ToDo.Service;

namespace MinimalToDoAp
{
    public static class ServiceCollectionExtension 
    {
        public static IServiceCollection withapplicationservice(this IServiceCollection services)
        {
            // MediatR handlers
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblyContaining<AddOrUpdateToDoCommandHandler>();
                cfg.RegisterServicesFromAssemblyContaining<GetToDoQueryHandler>();
                cfg.RegisterServicesFromAssemblyContaining<DeleteToDoCommandHandler>();
            });

            //  Mongo
            var mongoClient = new MongoClient("mongodb+srv://codewithprdu_db_user:tLG4P8LjzbAlt8r5@cluster0.9btv6dt.mongodb.net/");
            var mongoDatabase = mongoClient.GetDatabase("MinimalToDoDb");
            services.AddSingleton<IMongoDatabase>(mongoDatabase);
            //  Add your custom service!
            services.AddScoped<ToDoService>();

            return services;
        }
    }
}
