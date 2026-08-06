// 4ta bosqich
// 1 - hozirlash/sozlash
// 2 - qurish
// 3 - iste'mol qilish
// 4 - ishga tushirish


using WebAPI;

// 1 - hozirlash/sozlash
var builder = WebApplication.CreateBuilder();
builder.Services.AddControllers();
builder.Services.AddNpgsql<AppDbContext>("Host=localhost;Port=5432;Username=postgres;Password=123;Database=dars709;");


// 2 - qurish
var app = builder.Build();

// 3 - iste'mol qilish
app.MapControllers();

// 4 - ishga tushirish
app.Run();