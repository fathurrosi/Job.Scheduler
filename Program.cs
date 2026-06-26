using Job.Scheduler.Implements;
using Job.Scheduler.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.WindowsServices;
using Microsoft.Extensions.Logging;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

if (WindowsServiceHelpers.IsWindowsService())
{
    builder.Services.AddWindowsService(options =>
    {
        options.ServiceName = "MANDe Scheduler";
    });
}

#region Repositories

builder.Services.AddTransient<IHistoryRepository, HistoryRepository>();
builder.Services.AddTransient<ISourceRepository, SourceRepository>();
builder.Services.AddTransient<ITargetRepository, TargetRepository>();
//builder.Services.AddTransient<ISchedulerRepository, SchedulerRepository>();


#endregion

#region Services

builder.Services.AddScoped<ISourceExecutor, SourceExecutor>();
builder.Services.AddScoped<ITargetExecutor, TargetExecutor>();

#endregion

#region Quartz
builder.Services.AddSingleton<SchedulerListener>();

builder.Services.AddQuartz(options =>
{
    options.UseMicrosoftDependencyInjectionJobFactory();
    options.AddJobListener<SchedulerListener>();
});

builder.Services.AddQuartzHostedService(options =>
{
    options.WaitForJobsToComplete = true;
});

#endregion

#region Bootstrapper

builder.Services.AddSingleton<SchedulerBootstrapper>();
builder.Services.AddHostedService(
    provider => provider.GetRequiredService<SchedulerBootstrapper>());

#endregion

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var host = builder.Build();

await host.RunAsync();

//using Job.Scheduler.Implements;
//using Job.Scheduler.Interfaces;
//using Job.Scheduler.Schedulers;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using System.Reflection;

//var builder = Host.CreateApplicationBuilder(args);
//// Repositories

//builder.Services.AddScoped<ISourceExecutor, SourceExecutor>();
//builder.Services.AddScoped<ITargetExecutor, TargetExecutor>();
//builder.Services.AddTransient<IHistoryRepository, HistoryRepository>();
//builder.Services.AddTransient<ISourceRepository, SourceRepository>();
//builder.Services.AddTransient<ITargetRepository, TargetRepository>();
//// Jobs
//builder.Services.Scan(scan => scan
//    .FromAssemblyOf<ITaskStrategy>()
//    .AddClasses(classes => classes.AssignableTo<ITaskStrategy>())
//    .AsImplementedInterfaces()
//    .WithScopedLifetime());
//;

//// Runner
//builder.Services.AddTransient<SchedulerRunner>();

//using var host = builder.Build();

//using var scope = host.Services.CreateScope();

//var runner = scope.ServiceProvider.GetRequiredService<SchedulerRunner>();

////var taskCode = args.FirstOrDefault();
//var taskCode = args.FirstOrDefault() ?? "ALL";
//if (string.IsNullOrWhiteSpace(taskCode))
//{
//    Console.WriteLine("Usage: Job.Scheduler.exe <TASK_CODE>");

//    Console.WriteLine("Example: Job.Scheduler.exe SYNC_COUNTRY");

//    return;
//}

//try
//{

//    if (taskCode == "ALL" ||
//        taskCode == "all" ||
//        taskCode == "*")
//    {
//        var codes = typeof(SchedulerCode)
//            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
//            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
//            .Select(f => (string)f.GetRawConstantValue()!)
//            .ToList();
//        foreach (var code in codes)
//        {
//            Console.WriteLine($"Starting task '{code}'...");
//            await runner.RunAsync(code);
//            Console.WriteLine($"Task '{code}' completed successfully.");
//        }
//    }
//    else
//    {
//        Console.WriteLine($"Starting task '{taskCode}'...");
//        await runner.RunAsync(taskCode);
//        Console.WriteLine($"Task '{taskCode}' completed successfully.");
//    }

//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Task '{taskCode}' failed.");
//    Console.WriteLine(ex.ToString());

//    Environment.ExitCode = 1;
//}