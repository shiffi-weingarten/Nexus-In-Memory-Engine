var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngular",
    p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

// Initialize database with Students table
try
{
    var editor = DataEngineProject.Core.DatabaseManager.Instance.CreateTable("Students");
    var studentsTable = editor
        .AddColumn("ID", "int")
        .AddColumn("Name", "string")
        .AddColumn("Age", "int")
        .AddColumn("City", "string")
        .AddColumn("IsActive", "bool")
        .Build();
    DataEngineProject.Core.DatabaseManager.Instance.AddTableToDatabase(studentsTable);
    Console.WriteLine("Students table created successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"Error creating table: {ex.Message}");
}

app.Run();
