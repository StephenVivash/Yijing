var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("yijing", "../Yijing.Server/Yijing.Server.csproj");

builder.Build().Run();
