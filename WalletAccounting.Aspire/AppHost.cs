using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var seq = builder
    .AddSeq("seq", port: 5341)
    .WithImageTag("latest")
    .WithContainerName("seq");

// var sql = builder
//     .AddSqlServer("sql",port:14333)
//     .WithContainerName("dev-sqlserver")
//     .WithEnvironment("ACCEPT_EULA", "Y")
//     .WithVolume("sql-data", "/var/opt/mssql")
//     .WithLifetime(ContainerLifetime.Persistent);

builder.AddProject<WalletAccounitg_API>("API")
    .WithReference(seq);

builder.Build().Run();