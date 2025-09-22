//var builder = WebApplication.CreateBuilder(args);
//var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

//app.Run();
using SharedDb;
using Microsoft.EntityFrameworkCore;
using UserGraphQL.GraphQL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Thêm CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowFrontend",
		policy =>
		{
			policy.WithOrigins("http://localhost:5173") // FE Vite
				  .AllowAnyHeader()
				  .AllowAnyMethod();
		});
});

builder.Services
	.AddGraphQLServer()
	.AddQueryType<Query>()
	.AddMutationType<Mutation>();

var app = builder.Build();

app.UseCors("AllowFrontend");

app.MapGraphQL("/graphql");

app.Run();
