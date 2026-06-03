var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Interview_ReadsApi>("reads-api");
builder.AddProject<Projects.Interview_ContentApi>("content-api");

builder.Build().Run();
