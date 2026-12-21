var builder = WebApplication.CreateBuilder(args);

DBConn.DBGameServer = builder.Configuration.GetConnectionString("DBGameServer");

// Add services to the container.
builder.Services.AddControllersWithViews();

// 在 Program.cs 中，为控制器添加 JSON 配置
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 设置为 null，表示不转换属性名，保留原始大小写
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
