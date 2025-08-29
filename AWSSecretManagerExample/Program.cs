using Amazon.Extensions.Configuration.SystemsManager;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonSecretsManager>();

if (!builder.Environment.IsDevelopment())
    builder.Configuration.AddSystemsManager(source =>
    {
        source.Path = $"/aws/reference/secretsmanager/{builder.Environment.EnvironmentName}/XProject/ConnectionString";
        source.Optional = false;
        source.ReloadAfter = TimeSpan.FromMinutes(5);
    });



var app = builder.Build();

app.MapGet("/connectionstring", (IConfiguration configuration) =>
{
    return configuration["ConnectionString"];
});

app.MapGet("/secret", async (IAmazonSecretsManager amazonSecretsManager) =>
{
    var request = new GetSecretValueRequest()
    {
        SecretId = "prod/XProject/ConnectionString"
    };

    var data = await amazonSecretsManager.GetSecretValueAsync(request);
    return Results.Ok(data.SecretString);
});


app.MapGet("/previous-version", async (IAmazonSecretsManager amazonSecretsManager) =>
{
    var request = new GetSecretValueRequest()
    {
        SecretId = "prod/XProject/ConnectionString",
        VersionStage = "AWSPREVIOUS"
    };

    var data = await amazonSecretsManager.GetSecretValueAsync(request);
    return Results.Ok(data.SecretString);
});

app.Run();
