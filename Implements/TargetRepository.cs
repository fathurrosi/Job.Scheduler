using Dapper;
using Job.Scheduler.Entities;
using Job.Scheduler.Interfaces; 
using System.Data;

namespace Job.Scheduler.Implements
{
    public sealed class TargetRepository : ITargetRepository
    {
        private readonly ITargetExecutor _executor;

        public TargetRepository(ITargetExecutor executor)
        {
            _executor = executor;
        }

        public async Task<bool> SaveCountries(
            List<EtdmsVaCountry> countries )
        {

            try
            {
                var table = CreateCountryTable(countries);

                var parameters = new DynamicParameters();
                parameters.Add(
                    "@Countries",
                    table.AsTableValuedParameter("dbo.tp_VA_COUNTRY"));

                var affectedRows = await _executor.ExecuteNonQueryAsync(
                    "sp_SaveCountries",
                    parameters);

                return affectedRows > 0;
            }
            catch (Exception )
            {
                throw;
            }
        } 
        public async Task<bool> SaveDisciplines(List<EtdmsVaDiscipline> disciplines)
        {
            var table = CreateDisciplineTable(disciplines);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Disciplines",
                table.AsTableValuedParameter("dbo.tp_VA_DISCIPLINE"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveDisciplines",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveSectors(List<EtdmsVaSector> sectors)
        {
            var table = CreateSectorTable(sectors);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Sectors",
                table.AsTableValuedParameter("dbo.tp_VA_SECTOR"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveSectors",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveDocumentTypes(List<EtdmsVaDocumentType> documentTypes)
        {
            var table = CreateDocumentTypeTable(documentTypes);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@DocumentTypes",
                table.AsTableValuedParameter("dbo.tp_VA_DOCUMENT_TYPE"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveDocumentTypes",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveOriginators(List<EtdmsVaOriginator> originators)
        {
            var table = CreateOriginatorTable(originators);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Originators",
                table.AsTableValuedParameter("dbo.tp_VA_ORIGINATOR"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveOriginators",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveSites(List<EtdmsVaSite> sites)
        {
            var table = CreateSiteTable(sites);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Sites",
                table.AsTableValuedParameter("dbo.tp_VA_SITE"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveSites",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SavePhases(List<EtdmsVaPhase> phases)
        {
            var table = CreatePhaseTable(phases);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Phases",
                table.AsTableValuedParameter("dbo.tp_VA_PHASE"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SavePhases",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveSystems(List<EtdmsVaSystem> systems)
        {
            var table = CreateSystemTable(systems);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Systems",
                table.AsTableValuedParameter("dbo.tp_VA_SYSTEM"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveSystems",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveTypeRestrictions(
            List<EtdmsVaTypeRestriction> typeRestrictions)
        {
            var table = CreateTypeRestrictionTable(typeRestrictions);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@TypeRestrictions",
                table.AsTableValuedParameter("dbo.tp_VA_TYPE_RESTRICTION"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveTypeRestrictions",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveUnits(List<EtdmsVaUnit> units)
        {
            var table = CreateUnitTable(units);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Units",
                table.AsTableValuedParameter("dbo.tp_VA_UNIT"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveUnits",
                parameters);

            return affectedRows > 0;
        }

        public async Task<bool> SaveMddms(List<EtdmsMddm> mddms)
        {
            var table = CreateMddmTable(mddms);

            var parameters = new DynamicParameters();
            parameters.Add(
                "@Mddms",
                table.AsTableValuedParameter("dbo.tp_MDDM"));

            var affectedRows = await _executor.ExecuteNonQueryAsync(
                "sp_SaveMddms",
                parameters);

            return affectedRows > 0;
        }

        #region Create DataTables

        private static DataTable CreateMddmTable(
    IEnumerable<EtdmsMddm> mddms)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsMddm.MddmId), typeof(int));
            table.Columns.Add(nameof(EtdmsMddm.SiteModificationNumber), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.DocumentId), typeof(int));
            table.Columns.Add(nameof(EtdmsMddm.DocumentNumber), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.PhaseCode), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.RevisionNumber), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Remark), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.UserName), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Role), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsMddm.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsMddm.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.UpdatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Country), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Site), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Sector), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Originator), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.DisciplineCode), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Status), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.Title), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.DocumentType), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.SystemCode), typeof(string));
            table.Columns.Add(nameof(EtdmsMddm.UnitCode), typeof(string));

            foreach (var mddm in mddms)
            {
                table.Rows.Add(
                    mddm.MddmId,
                    mddm.SiteModificationNumber ?? (object)DBNull.Value,
                    mddm.DocumentId ?? (object)DBNull.Value,
                    mddm.DocumentNumber ?? (object)DBNull.Value,
                    mddm.PhaseCode ?? (object)DBNull.Value,
                    mddm.RevisionNumber ?? (object)DBNull.Value,
                    mddm.Remark ?? (object)DBNull.Value,
                    mddm.UserName ?? (object)DBNull.Value,
                    mddm.Role ?? (object)DBNull.Value,
                    mddm.CreatedDate ?? (object)DBNull.Value,
                    mddm.UpdatedDate ?? (object)DBNull.Value,
                    mddm.CreatedBy ?? (object)DBNull.Value,
                    mddm.UpdatedBy ?? (object)DBNull.Value,
                    mddm.Country ?? (object)DBNull.Value,
                    mddm.Site ?? (object)DBNull.Value,
                    mddm.Sector ?? (object)DBNull.Value,
                    mddm.Originator ?? (object)DBNull.Value,
                    mddm.DisciplineCode ?? (object)DBNull.Value,
                    mddm.Status ?? (object)DBNull.Value,
                    mddm.Title ?? (object)DBNull.Value,
                    mddm.DocumentType ?? (object)DBNull.Value,
                    mddm.SystemCode ?? (object)DBNull.Value,
                    mddm.UnitCode ?? (object)DBNull.Value);
            }

            return table;
        }
        private static DataTable CreateCountryTable(
    IEnumerable<EtdmsVaCountry> countries)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaCountry.CountryCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaCountry.CountryName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaCountry.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaCountry.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaCountry.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaCountry.UpdatedBy), typeof(string));

            foreach (var country in countries)
            {
                table.Rows.Add(
                    country.CountryCode,
                    country.CountryName ?? (object)DBNull.Value,
                    country.CreatedDate ?? (object)DBNull.Value,
                    country.UpdatedDate ?? (object)DBNull.Value,
                    country.CreatedBy ?? (object)DBNull.Value,
                    country.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateDisciplineTable(
            IEnumerable<EtdmsVaDiscipline> disciplines)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaDiscipline.DisciplineCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaDiscipline.DisciplineName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaDiscipline.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaDiscipline.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaDiscipline.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaDiscipline.UpdatedBy), typeof(string));

            foreach (var discipline in disciplines)
            {
                table.Rows.Add(
                    discipline.DisciplineCode,
                    discipline.DisciplineName ?? (object)DBNull.Value,
                    discipline.CreatedDate ?? (object)DBNull.Value,
                    discipline.UpdatedDate ?? (object)DBNull.Value,
                    discipline.CreatedBy ?? (object)DBNull.Value,
                    discipline.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateSectorTable(
            IEnumerable<EtdmsVaSector> sectors)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaSector.SectorId), typeof(int));
            table.Columns.Add(nameof(EtdmsVaSector.SiteCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSector.SectorCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSector.SectorName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSector.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaSector.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaSector.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSector.UpdatedBy), typeof(string));

            foreach (var sector in sectors)
            {
                table.Rows.Add(
                    sector.SectorId,
                    sector.SiteCode,
                    sector.SectorCode,
                    sector.SectorName ?? (object)DBNull.Value,
                    sector.CreatedDate ?? (object)DBNull.Value,
                    sector.UpdatedDate ?? (object)DBNull.Value,
                    sector.CreatedBy ?? (object)DBNull.Value,
                    sector.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateDocumentTypeTable(
            IEnumerable<EtdmsVaDocumentType> documentTypes)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaDocumentType.DocumentTypeCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaDocumentType.DocumentTypeName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaDocumentType.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaDocumentType.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaDocumentType.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaDocumentType.UpdatedBy), typeof(string));

            foreach (var documentType in documentTypes)
            {
                table.Rows.Add(
                    documentType.DocumentTypeCode,
                    documentType.DocumentTypeName ?? (object)DBNull.Value,
                    documentType.CreatedDate ?? (object)DBNull.Value,
                    documentType.UpdatedDate ?? (object)DBNull.Value,
                    documentType.CreatedBy ?? (object)DBNull.Value,
                    documentType.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateOriginatorTable(
            IEnumerable<EtdmsVaOriginator> originators)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaOriginator.OriginatorCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaOriginator.OriginatorName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaOriginator.Type), typeof(string));
            table.Columns.Add(nameof(EtdmsVaOriginator.Address), typeof(string));
            table.Columns.Add(nameof(EtdmsVaOriginator.Logo), typeof(byte[]));
            table.Columns.Add(nameof(EtdmsVaOriginator.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaOriginator.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaOriginator.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaOriginator.UpdatedBy), typeof(string));

            foreach (var originator in originators)
            {
                table.Rows.Add(
                    originator.OriginatorCode,
                    originator.OriginatorName ?? (object)DBNull.Value,
                    originator.Type ?? (object)DBNull.Value,
                    originator.Address ?? (object)DBNull.Value,
                    originator.Logo ?? (object)DBNull.Value,
                    originator.CreatedDate ?? (object)DBNull.Value,
                    originator.UpdatedDate ?? (object)DBNull.Value,
                    originator.CreatedBy ?? (object)DBNull.Value,
                    originator.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateSiteTable(
            IEnumerable<EtdmsVaSite> sites)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaSite.SiteCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSite.SiteName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSite.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaSite.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaSite.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSite.UpdatedBy), typeof(string));

            foreach (var site in sites)
            {
                table.Rows.Add(
                    site.SiteCode,
                    site.SiteName ?? (object)DBNull.Value,
                    site.CreatedDate ?? (object)DBNull.Value,
                    site.UpdatedDate ?? (object)DBNull.Value,
                    site.CreatedBy ?? (object)DBNull.Value,
                    site.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreatePhaseTable(
            IEnumerable<EtdmsVaPhase> phases)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaPhase.PhaseCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaPhase.PhaseName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaPhase.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaPhase.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaPhase.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaPhase.UpdatedBy), typeof(string));

            foreach (var phase in phases)
            {
                table.Rows.Add(
                    phase.PhaseCode,
                    phase.PhaseName ?? (object)DBNull.Value,
                    phase.CreatedDate ?? (object)DBNull.Value,
                    phase.UpdatedDate ?? (object)DBNull.Value,
                    phase.CreatedBy ?? (object)DBNull.Value,
                    phase.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateSystemTable(
            IEnumerable<EtdmsVaSystem> systems)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaSystem.SystemCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSystem.SystemName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSystem.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaSystem.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaSystem.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaSystem.UpdatedBy), typeof(string));

            foreach (var system in systems)
            {
                table.Rows.Add(
                    system.SystemCode,
                    system.SystemName ?? (object)DBNull.Value,
                    system.CreatedDate ?? (object)DBNull.Value,
                    system.UpdatedDate ?? (object)DBNull.Value,
                    system.CreatedBy ?? (object)DBNull.Value,
                    system.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateTypeRestrictionTable(
            IEnumerable<EtdmsVaTypeRestriction> typeRestrictions)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaTypeRestriction.TypeRestrictionCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaTypeRestriction.TypeRestrictionName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaTypeRestriction.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaTypeRestriction.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaTypeRestriction.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaTypeRestriction.UpdatedBy), typeof(string));

            foreach (var typeRestriction in typeRestrictions)
            {
                table.Rows.Add(
                    typeRestriction.TypeRestrictionCode,
                    typeRestriction.TypeRestrictionName ?? (object)DBNull.Value,
                    typeRestriction.CreatedDate ?? (object)DBNull.Value,
                    typeRestriction.UpdatedDate ?? (object)DBNull.Value,
                    typeRestriction.CreatedBy ?? (object)DBNull.Value,
                    typeRestriction.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }

        private static DataTable CreateUnitTable(
            IEnumerable<EtdmsVaUnit> units)
        {
            var table = new DataTable();

            table.Columns.Add(nameof(EtdmsVaUnit.UnitId), typeof(int));
            table.Columns.Add(nameof(EtdmsVaUnit.UnitCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaUnit.SystemCode), typeof(string));
            table.Columns.Add(nameof(EtdmsVaUnit.UnitName), typeof(string));
            table.Columns.Add(nameof(EtdmsVaUnit.CreatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaUnit.UpdatedDate), typeof(DateTime));
            table.Columns.Add(nameof(EtdmsVaUnit.CreatedBy), typeof(string));
            table.Columns.Add(nameof(EtdmsVaUnit.UpdatedBy), typeof(string));

            foreach (var unit in units)
            {
                table.Rows.Add(
                    unit.UnitId,
                    unit.UnitCode ?? (object)DBNull.Value,
                    unit.SystemCode ?? (object)DBNull.Value,
                    unit.UnitName ?? (object)DBNull.Value,
                    unit.CreatedDate ?? (object)DBNull.Value,
                    unit.UpdatedDate ?? (object)DBNull.Value,
                    unit.CreatedBy ?? (object)DBNull.Value,
                    unit.UpdatedBy ?? (object)DBNull.Value);
            }

            return table;
        }
        #endregion
    }

}