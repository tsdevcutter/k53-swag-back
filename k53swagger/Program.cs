using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 2. Customize Swagger Metadata
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "K53 Learner's API",
        Version = "v1",
        Description = "An API for South African Road Rules, Signs, and Vehicle Controls."
    });
});

// 3. Enable CORS for your Angular Application
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Default Angular port
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 4. Configure Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "K53 API v1");
    });
}

app.UseHttpsRedirection();

// Apply the CORS policy
app.UseCors("AngularClient");

app.UseAuthorization();

app.MapControllers();

app.Run();