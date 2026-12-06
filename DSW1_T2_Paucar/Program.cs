using DSW1_T2_Paucar.Repository;
using DSW1_T2_Paucar.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Este campo es obligatorio.");
    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(_ => "El valor ingresado debe ser numérico.");
    options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(value =>
        $"El valor '{value}' no es válido.");
    options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(value =>
        $"El valor '{value}' no es válido.");
    options.ModelBindingMessageProvider.SetNonPropertyUnknownValueIsInvalidAccessor(() =>
        "El valor ingresado no es válido.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, field) =>
        $"El valor '{value}' no es válido para {field}. Verifique que sea numérico cuando corresponda.");
});

builder.Services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Vehiculo/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Vehiculo}/{action=Index}/{id?}");
app.Run();
