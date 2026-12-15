var builder = WebApplication.CreateBuilder(args);

// Register Swagger services
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

builder.Services.AddReverseProxy()
    .LoadFromConfig(
        builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

Console.WriteLine($"Current Environment: {app.Environment.EnvironmentName}");

// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

if (app.Environment.IsDevelopment())
{
    // Swagger UI configuration
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = "swagger";

        options.SwaggerEndpoint(
            "/product-docs/swagger/v1/swagger.json",
            "Product Service API");

        options.SwaggerEndpoint(
            "/order-docs/swagger/v1/swagger.json",
            "Order Service API");

        options.DocumentTitle = "E-Commerce API Gateway";
    });

    // app.UseSwaggerUI(options =>
    // {
    //     options.RoutePrefix = "swagger";

    //     options.ConfigObject.Urls = new[]
    //     {
    //         new Swashbuckle.AspNetCore.SwaggerUI.UrlDescriptor
    //         {
    //             Name = "Product Service API",
    //             Url = "/product-docs/swagger/v1/swagger.json"
    //         },
    //         new Swashbuckle.AspNetCore.SwaggerUI.UrlDescriptor
    //         {
    //             Name = "Order Service API",
    //             Url = "/order-docs/swagger/v1/swagger.json"
    //         }
    //     };

    //     options.DocumentTitle = "E-Commerce API Gateway";
    // });
}

//YARP Map API Gateway routes
app.MapReverseProxy();

app.Run();