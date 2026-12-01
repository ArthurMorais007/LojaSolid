using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;
using PrincípioSolid.Repositories;
using PrincípioSolid.Services;
using PrincípioSolid.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var departamentosIniciais = new List<Departamento>
{
    new()
    {
        DepartamentoID = 1,
        Nome = "Sistemas de Informação",
        Local = "Volta Redonda",
        Vagas = 40
    }
};

builder.Services.AddSingleton<RepositorioJson<Departamento>>(_ =>
    new RepositorioJson<Departamento>(
        "departamentos.json",
        d => d.DepartamentoID,
        "departamento",
        departamentosIniciais));

builder.Services.AddSingleton<IRepositorio<Departamento>>(sp =>
    sp.GetRequiredService<RepositorioJson<Departamento>>());

builder.Services.AddSingleton<ILeituraRepository<Departamento>>(sp =>
    sp.GetRequiredService<RepositorioJson<Departamento>>());

builder.Services.AddScoped<IRegraValidacao<Departamento>, NomeDepartamentoObrigatorioRule>();
builder.Services.AddScoped<IRegraValidacao<Departamento>, VagasValidasRule>();
builder.Services.AddScoped<IValidador<Departamento>, ValidadorAgregado<Departamento>>();

builder.Services.AddScoped<InstituicaoService>();

var app = builder.Build();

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();