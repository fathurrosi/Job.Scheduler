using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces;
using Job.Scheduler.Schedulers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;


namespace Job.Scheduler.Implements
{

    public sealed class SchedulerBootstrapper : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ISchedulerFactory _schedulerFactory;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<SchedulerBootstrapper> _logger;

        public SchedulerBootstrapper(
            IServiceProvider serviceProvider,
            ISchedulerFactory schedulerFactory,
            IHostEnvironment environment,
            ILogger<SchedulerBootstrapper> logger)
        {
            _serviceProvider = serviceProvider;
            _schedulerFactory = schedulerFactory;
            _environment = environment;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Scheduler Bootstrapper Started");

            using var scope = _serviceProvider.CreateScope();

            var repository = scope.ServiceProvider.GetRequiredService<ISourceRepository>();

            var scheduler = await _schedulerFactory.GetScheduler();

            var schedulers = await repository.GetSchedulers();

            foreach (var item in schedulers)
            {
                if (!item.IsActive || !item.IsRunning.Value)
                {
                    continue;
                }

                await RegisterJob(scheduler, item);

                // Execute immediately in Debug mode
                //if (_environment.IsDevelopment())
                //{
                //    await scheduler.TriggerJob(new JobKey(item.SchedulerCode));
                //}
            }

            _logger.LogInformation("Scheduler Bootstrapper Finished");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Scheduler Bootstrapper Stopped");

            return Task.CompletedTask;
        }

        private async Task RegisterJob(IScheduler scheduler, EtdmsScheduler item)
        {
            var jobKey = new JobKey(item.SchedulerCode);

            if (await scheduler.CheckExists(jobKey))
            {
                return;
            }

            var jobType = JobRegistry.Jobs[item.SchedulerCode];

            var job = JobBuilder.Create(jobType).WithIdentity(jobKey).Build();

            var trigger =
                TriggerBuilder.Create()
                    .WithIdentity(
                        $"{item.SchedulerCode}-trigger")
                    .ForJob(job)
                    .StartNow()
                    .WithSimpleSchedule(x =>
                        x.WithInterval(
                                TimeSpan.FromMinutes(
                                    item.IntervalMinutes ?? 1))
                         .RepeatForever())
                    .Build();

            await scheduler.ScheduleJob(
                job,
                trigger);

            _logger.LogInformation("{JobCode} registered", item.SchedulerCode);
        }
    }

    //public class SchedulerBootstrapper : IHostedService
    //{
    //    private readonly IServiceProvider _provider;
    //    private readonly ISchedulerFactory _factory;

    //    public SchedulerBootstrapper(
    //        IServiceProvider provider,
    //        ISchedulerFactory factory)
    //    {
    //        _provider = provider;
    //        _factory = factory;
    //    }

    //    public async Task StartAsync(
    //        CancellationToken cancellationToken)
    //    {
    //        using var scope =
    //            _provider.CreateScope();

    //        var repo =
    //            scope.ServiceProvider
    //                .GetRequiredService<ISchedulerRepository>();

    //        var jobs =
    //            await repo.GetActiveJobs();

    //        var scheduler =
    //            await _factory.GetScheduler();

    //        foreach (var item in jobs)
    //        {
    //            if (!item.IS_ACTIVE ||
    //                !item.IS_RUNNING)
    //            {
    //                continue;
    //            }

    //            var job =
    //                JobBuilder
    //                    .Create<CountryJob>()
    //                    .WithIdentity(
    //                        item.SCHEDULER_CODE)
    //                    .Build();

    //            var trigger =
    //                TriggerBuilder
    //                    .Create()
    //                    .ForJob(job)
    //                    .StartNow()
    //                    .WithSimpleSchedule(x =>
    //                        x.WithInterval(
    //                            TimeSpan.FromMinutes(
    //                                item.INTERVAL_MINUTES))
    //                         .RepeatForever())
    //                    .Build();

    //            await scheduler.ScheduleJob(
    //                job,
    //                trigger);
    //        }
    //    }

    //    public Task StopAsync(
    //        CancellationToken cancellationToken)
    //    {
    //        return Task.CompletedTask;
    //    }
    //}
}
