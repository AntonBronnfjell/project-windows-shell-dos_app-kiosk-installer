using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IEFBaseUnit : IDisposable
    {
        void CreateNew<T>(T entity) where T : class;

        void UpdateEntity<T>(T entity) where T : class;

        void DeleteEntity<T>(T entity) where T : class;

        int Count<T>(T entity) where T : class;

        void deleteTodayProductionData(DateTime date);

        List<Infrastructure.EFModel.ProductionScreenListItems> GetProductionScreenListItemsForStartDate(DateTime date);
        Infrastructure.EFModel.ScaleRecordsHistory GetScaleRecordHistoryByPartNumberAndSerialNumber(string partNumber, string serialNumber);

        //T FindById<T>(int id) where T : DomainBase.DomainBase;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
        TEntity DefaultCreateAndRetrieveEntity<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
        void DefaultCreate<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
        void DefaultUpdate<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
        void DefaultDestroy<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class;

        IEnumerable<TEntity> DefaultRetrieve<TEntity, TDataEntity>()
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class;

        List<Infrastructure.EFModel.ScaleProducts> RetrieveScaleProducts();

        void SetOTPExpired(int otp);

        List<Infrastructure.EFModel.ScaleReworkOTPSListItems> RetrieveAllScaleReworkOTPListItems();
        List<Infrastructure.EFModel.ScaleReworkOTPSListItems> RetrieveActiveScaleReworkOTPListItems();
        List<Infrastructure.EFModel.ScaleReworkOTPSListItems> RetrieveActiveScaleReworkOTPSForLineId(int lineId);
        List<Infrastructure.EFModel.ScaleReworkOTPSListItems> RetrieveScaleReworkOTPSForLineId(int lineId);
        Infrastructure.EFModel.ScaleReworkOTPSListItems RetrieveLastOTPForLineId(int lineId);
        Infrastructure.EFModel.ScaleReworkAccessUsers RetrieveScaleUserAccessByAccess(string access);
        Infrastructure.EFModel.ScaleOTPS RetrieveScaleOTPByOTP(int otp);

        //List<Infrastructure.EFModel.LinesProductionHours> RetrieveLineProductionHoursByAreaIdAndDate(DateTime fromDate, DateTime toDate, int areaId);
        //List<Infrastructure.EFModel.LinesProductionHours> RetrieveLineProductionHoursByLineAndDate(DateTime from, DateTime to, int lineId);
        //Infrastructure.EFModel.LinesProductionHours RetrieveLineProductionHourById(int id);
        //Infrastructure.EFModel.LinesProductionHoursHistory RetrieveProductionHoursHistoryByRecordId(int recordId);
        //List<Infrastructure.EFModel.ProductionScreens> RetrieveProductionScreenItemsForToday();

        List<Infrastructure.EFModel.ScaleRecords> RetrieveScaleRecordsForDateFromTo(DateTime from, DateTime to);
        int CountScaleRecordsFromTo(DateTime from, DateTime to);
        int CountScaleRecordsFromToLineId(DateTime from, DateTime to, int lineId);
        int CountTodayProducedForLineId(DateTime date, int lineId);
        int CountScaleRecordsFromTodayLineId(DateTime from, int lineId);

        Infrastructure.EFModel.ScaleReworksListItems RetrieveScaleReworkListItemBySerialNumber(string serialNumber);
        Infrastructure.EFModel.ScaleRecordsListItems RetrieveScaleRecordListItemBySerialNumber(string serialNumber);
        List<Infrastructure.EFModel.ScaleRecordsListItems> RetrieveScaleRecordsListItemsOfSerialNumber(string serialNumber);
        List<Infrastructure.EFModel.ScaleReworksListItems> RetrieveScaleReworksListItemsOfSerialNumber(string serialNumber);
    }
}