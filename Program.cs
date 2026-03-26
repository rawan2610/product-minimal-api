using ProductMinimalApi.Models;
using ProductMinimalApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Seed test data at startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "Laptop", Price = 1500},
            new Product { Name = "Smartphone", Price = 800},
            new Product { Name = "Headphones", Price = 150}
        );
        context.SaveChanges();
        Console.WriteLine("Seeded test data successfully!");
    }
}


// Get all products
app.MapGet("/api/products", async (AppDbContext context) =>
    await context.Products.ToListAsync()
);

// Get product by id
app.MapGet("/api/products/{id}", async (int id, AppDbContext context) =>
    await context.Products.FindAsync(id) is Product product ? Results.Ok(product) : Results.NotFound()
);

app.MapPost("/api/products", async (Product product, AppDbContext context) =>
{
   // try
    //{
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return Results.Created($"/api/products/{product.Id}", product);
    //}
    //catch (Exception ex)
    //{
    //    return Results.Problem(ex.InnerException?.Message ?? ex.Message);
    //}
});
// Update product
app.MapPut("/api/products", async (Product updatedProduct, AppDbContext context) =>
{
    var product = await context.Products.FindAsync(updatedProduct.Id);
    if (product == null) return Results.NotFound();

    product.Name = updatedProduct.Name;
    product.Price = updatedProduct.Price;

    await context.SaveChangesAsync();
    return Results.Ok(product);
});

//note: DONT Reseed IDs/recycle your key values! Deleting a row leaves a "gap" in the sequence.Rearranging IDs is not recommended,IDs are meant to be stable identifiers, not sequential display numbers.
//this is auto increment "db handles it"
app.MapDelete("/api/products/{id}", async (int id, AppDbContext context) =>
{
    var product = await context.Products.FindAsync(id);
    if (product == null) return Results.NotFound();

    context.Products.Remove(product);
    await context.SaveChangesAsync();
    return Results.Ok();
});
//app.UseDeveloperExceptionPage();
app.Run();