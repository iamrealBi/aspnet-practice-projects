var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); // API chỉ cần Controller (không cần Views)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();  // Swagger = menu điện tử test API

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Mở trang Swagger tại /swagger
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
