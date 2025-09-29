using Microsoft.EntityFrameworkCore;
using API_ManytoMany.Application;
using API_ManytoMany.Infrastructure;
using API_ManytoManySln.Data;
using API_ManytoManySln.Domain;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<UserPostContext>(option => { option.UseSqlServer(builder.Configuration.GetConnectionString("Dbcon")); });
builder.Services.AddScoped<UserRepo>();
builder.Services.AddScoped<IUserPost<Post, int>, PostRepo>();

builder.Services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddScoped<PostService>();

builder.Services.AddScoped<UserService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
