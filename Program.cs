
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ApplicationDBContext>();
builder.Services.AddScoped<IAppointmentService, AppointmentService >();
builder.Services.AddScoped<IDoctorService, DoctorService >();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ISchedule_slotService, Schedule_slotService>();
 
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging(config =>
    {
        config.AddConsole();
        config.SetMinimumLevel(LogLevel.Information);
    });
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();