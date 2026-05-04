using Microsoft.EntityFrameworkCore;
using SchoolExam.BusinessLayer.Abstract;
using SchoolExam.BusinessLayer.Concrete;
using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.DataAccessLayer.Concrete;
using SchoolExam.DataAccessLayer.EntityFramework;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// DbContext qeydiyyatı
builder.Services.AddDbContext<SchoolExamContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlConnection"));
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddRazorPages();

builder.Services.AddScoped<IExamService, ExamManager>();
builder.Services.AddScoped<IExamDal, EfExamDal>();

builder.Services.AddScoped<ILessonService, LessonManager>();
builder.Services.AddScoped<ILessonDal, EfLessonDal>();

builder.Services.AddScoped<IStudentService, StudentManager>();
builder.Services.AddScoped<IStudentDal, EfStudentDal>();


builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SchoolExam API V1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
