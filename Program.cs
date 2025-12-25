using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SignalRTraining.Data;

using SignalRTraining.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseDefaultFiles();  
app.UseStaticFiles();    

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapHub<OrderHub>("/hubs/orders");
app.MapHub<ProductHub>("/hubs/products");
app.MapHub<CartHub>("/hubs/cart");
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapHub<BasicChatHub>("/hubs/chat");

app.MapHub<UserHub>("/hubs/users");


app.Run();