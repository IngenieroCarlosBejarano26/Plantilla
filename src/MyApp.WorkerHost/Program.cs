using MyApp.WorkerHost.Extensions;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.AddWorkerHost();

builder.Build().Run();
