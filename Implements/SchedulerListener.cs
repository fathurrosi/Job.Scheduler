using Job.Scheduler.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Listener;
 
namespace Job.Scheduler.Implements
{
    public sealed class SchedulerListener : JobListenerSupport
    {
        private readonly IServiceProvider _serviceProvider;

        public SchedulerListener(
            IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public override string Name =>
            nameof(SchedulerListener);

        public override async Task JobWasExecuted(
            IJobExecutionContext context,
            JobExecutionException? jobException,
            CancellationToken cancellationToken = default)
        {
            using var scope =
                _serviceProvider.CreateScope();

            var repository =
                scope.ServiceProvider
                    .GetRequiredService<ISourceRepository>();

            var schedulerCode =
                context.JobDetail.Key.Name;

            await repository.UpdateRunInformation(
                schedulerCode,
                DateTime.Now,
                context.NextFireTimeUtc?.LocalDateTime);
        }
    }

}
