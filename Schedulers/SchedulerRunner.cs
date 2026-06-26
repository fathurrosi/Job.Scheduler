
//namespace Job.Scheduler.Schedulers
//{
//    public sealed class SchedulerRunner
//    {
//        private readonly IEnumerable<ITaskStrategy> _tasks;

//        public SchedulerRunner(IEnumerable<ITaskStrategy> tasks)
//        {
//            _tasks = tasks;
//        }

//        public async Task RunAsync(string taskCode)
//        {
//            var job = _tasks.SingleOrDefault(
//                x => x.TaskCode.Equals(
//                    taskCode,
//                    StringComparison.OrdinalIgnoreCase));

//            if (job is null)
//            {
//                throw new InvalidOperationException(
//                    $"Task '{taskCode}' is not registered.");
//            }

//            await job.ExecuteAsync();
//        }
//    }
//}
