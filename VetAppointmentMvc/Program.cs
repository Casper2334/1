using Microsoft.EntityFrameworkCore;
using VetAppointmentMvc.Data;
using VetAppointmentMvc.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("VetAppointmentDb"));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Clients.RemoveRange(context.Clients);
    context.Pets.RemoveRange(context.Pets);
    context.Appointments.RemoveRange(context.Appointments);
    await context.SaveChangesAsync();

    var client1 = new Client { FullName = "Іван Петренко", Phone = "+380991234567" };
    var client2 = new Client { FullName = "Марія Коваленко", Phone = "+380671234567" };
    context.Clients.AddRange(client1, client2);
    await context.SaveChangesAsync();

    context.Pets.AddRange(
        new Pet { Name = "Барсік", Species = "Кіт", Age = 3, ClientId = client1.Id },
        new Pet { Name = "Рекс", Species = "Собака", Age = 5, ClientId = client2.Id }
    );
    await context.SaveChangesAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Appointments}/{action=Index}/{id?}");

app.Run();