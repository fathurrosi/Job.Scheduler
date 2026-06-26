 
using Job.Scheduler.Schedulers.Tasks;
 
namespace Job.Scheduler.Schedulers
{
    public static class JobRegistry
    {
        public static readonly Dictionary<string, Type>
            Jobs = new()
            {
                ["SYNC_COUNTRY"] = typeof(SyncCountry),
                ["SYNC_MDDM"] = typeof(SyncMddm),
                ["SYNC_DISCIPLINE"] = typeof(SyncDiscipline),
                ["SYNC_DOCUMENT_TYPE"] = typeof(SyncDocumentType),
                ["SYNC_ORIGINATOR"] = typeof(SyncOriginator),
                ["SYNC_PHASE"] = typeof(SyncPhase),
                ["SYNC_SECTOR"] = typeof(SyncSector),
                ["SYNC_SITE"] = typeof(SyncSite),
                ["SYNC_SYSTEM"] = typeof(SyncSystem),
                ["SYNC_TYPE_RESTRICTION"] = typeof(SyncTypeRestriction),
                ["SYNC_UNIT"] = typeof(SyncUnit)
            };

    }
    //public static class SchedulerCode
    //{
    //    public const string SyncMddm = "SYNC_MDDM";
    //    public const string SyncCountry = "SYNC_COUNTRY";
    //    public const string SyncDiscipline = "SYNC_DISCIPLINE";
    //    public const string SyncDocumentType = "SYNC_DOCUMENT_TYPE";
    //    public const string SyncOriginator = "SYNC_ORIGINATOR";
    //    public const string SyncPhase = "SYNC_PHASE";
    //    public const string SyncSector = "SYNC_SECTOR";
    //    public const string SyncSite = "SYNC_SITE";
    //    public const string SyncSystem = "SYNC_SYSTEM";
    //    public const string SyncTypeRestriction = "SYNC_TYPE_RESTRICTION";
    //    public const string SyncUnit = "SYNC_UNIT";
    //}
}
