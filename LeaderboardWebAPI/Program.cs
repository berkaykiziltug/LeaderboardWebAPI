using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Context;
using DataAccessLayer.Abstract;
using DataAccessLayer.Repositories;
using BusinessLayer.Abstract;
using BusinessLayer.Concrete;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<LeaderboardContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddScoped<IPlayerDal, PlayerRepository>();
builder.Services.AddScoped<IPlayerService, PlayerManager>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();



app.UseHttpsRedirection();
app.UseAuthorization();


app.MapControllers();


app.Run();
