using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

//Obtenemos la ruta de la API desde appsettings.json (https://localhost:5138/api/), que es donde se ejecuta Nomina.API
var apiBaseURL = builder.Configuration.GetValue<string>("ApiSettings:BaseUrl");

//Creamos una variable global HttpClient para consumir la API
builder.Services.AddHttpClient("MiAPI", client =>
{
    client.BaseAddress = new Uri(apiBaseURL);
});

//Configurar cookies para mantener la sesión en el navegador
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        //Manejamos la protección de la página

        //Si el usuario no está autenticado, lo redirigimos a la página de login
        options.LoginPath = "/Account/Login";

        options.AccessDeniedPath = "/Account/Negado";

        //Duración de la sesión
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        //Al refrescar la página, se reinicia el tiempo de expiración
        options.SlidingExpiration = true; //Sin esta opción (si fuera false), el usuario sería expulsado exactamente a los 20 minutos de haber iniciado sesión
    });

//Para guardar datos en la  sesión
builder.Services.AddSession();

//CORS: Cross-Origin Resource Sharing
//Permite que el cliente pueda consumir la API desde otro dominio
var cors = builder.Configuration.GetValue<string>("CorsSettings:MVCClient"); //Obtiene la URL desde la que se ejecuta este proyecto (Nomina.MVC), que es http://localhost:5173

builder.Services.AddCors(options =>
{
    options.AddPolicy("AlloMVC", policy =>
    {
        policy.WithOrigins(cors)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
