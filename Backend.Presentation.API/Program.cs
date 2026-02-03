using Backend.Presentation.API.Dtos;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
builder.Services.AddCors();

var app = builder.Build();

app.MapOpenApi();
app.UseHttpsRedirection();
app.UseCors(c => c.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());


app.MapGet("api/hero", () =>
{
    var heroes = new List<HeroDto>
    {
        new(1,
        "drem big. Achieve more. Visual Studio 2022",
        "Unleash your full potential"
        )
    };
    return Results.Ok(heroes);

});


app.Run();

