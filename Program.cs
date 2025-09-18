using Azure.Storage.Blobs;
using Wardrobe.Repo;
using Wardrobe.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();


// Dependency Injection for Blob Storage
builder.Services.AddSingleton(x =>
    new BlobServiceClient(builder.Configuration.GetValue<string>("AzureBlobStorageConnectionString")));
builder.Services.AddSingleton<IBlobService, BlobService>();
builder.Services.AddHttpClient();
builder.Services.AddAutoMapper(typeof(Program));

var app = builder.Build();



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
