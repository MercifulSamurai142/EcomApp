using Microsoft.AspNetCore.ResponseCompression;
using DotNetEnv;
using Supabase;

Env.Load(); // Load .env file

var builder = WebApplication.CreateBuilder(args);

// Read values from .env
var supabaseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL");
var supabaseKey = Environment.GetEnvironmentVariable("SUPABASE_KEY");

// Initialize Supabase client (singleton for DI)
var supabase = new Supabase.Client(supabaseUrl!, supabaseKey!);
await supabase.InitializeAsync();

builder.Services.AddSingleton(supabase);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();


app.MapRazorPages();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
