var builder = DistributedApplication.CreateBuilder(args);
var keykloak = builder.AddKeycloak("keycloak",6001)
    .WithDataVolume("keycloak-data");
builder.Build().Run();