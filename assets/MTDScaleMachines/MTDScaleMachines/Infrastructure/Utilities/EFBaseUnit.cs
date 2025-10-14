using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using AutoMapper;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class EFBaseUnit : IEFBaseUnit, IDisposable
    {
        private object _lockObject = new object();
        private DbContext GetContext(Type contextType)
        {
            lock (_lockObject)
            {
                DbContext context = null;
                context = Activator.CreateInstance(contextType) as DbContext;
                return context;
            }
        }

        private DbContext GetContextFor<T>() where T : class
        {
            Type type = typeof(T);
            var attribute = type.GetCustomAttributes(typeof(DbContextMappingAttribute), false).FirstOrDefault() as DbContextMappingAttribute;
            return GetContext(attribute.DbContextType);
        }

        private DbContext GetContextFor<T>(T entity) where T : class
        {
            return GetContextFor<T>();
        }

        public void CreateNew<T>(T entity) where T : class
        {
            var entities = GetContextFor(entity);
            entities.Set<T>().Add(entity);
            entities.SaveChanges();
        }

        public T CreateNewAndRetrieve<T>(T entity) where T : class
        {
            var entities = GetContextFor(entity);
            entities.Set<T>().Add(entity);
            entities.SaveChanges();
            return entity;
        }

        public void UpdateEntity<T>(T entity) where T : class
        {
            var entities = GetContextFor(entity);
            entities.Entry<T>(entity).State = System.Data.Entity.EntityState.Modified;
            entities.SaveChanges();
        }

        public void DeleteEntity<T>(T entity) where T : class
        {
            var entities = GetContextFor(entity);
            entities.Entry<T>(entity).State = System.Data.Entity.EntityState.Deleted;
            entities.SaveChanges();
        }

        public int Count<T>(T entity) where T : class
        {
            var entities = GetContextFor(entity);
            DbQuery<T> query = entities.Set<T>();
            return query.Count();
        }

        public List<EFModel.ScaleProducts> RetrieveScaleProducts()
        {
            return NGCoreEntities.ScaleProducts.SqlQuery("select * from ScaleProducts order by Name desc;").ToList<EFModel.ScaleProducts>();
        }

        private EFModel.NGCoreEntities NGCoreEntities { get { return GetContext(typeof(EFModel.NGCoreEntities)) as EFModel.NGCoreEntities; } }

        public List<EFModel.ScaleReworkOTPSListItems> RetrieveAllScaleReworkOTPListItems()
        {
            return NGCoreEntities.ScaleReworkOTPSListItems.SqlQuery("select * from ScaleReworkOTPSListItems order by Id desc;").ToList<EFModel.ScaleReworkOTPSListItems>();
        }

        public List<EFModel.ScaleReworkOTPSListItems> RetrieveActiveScaleReworkOTPListItems()
        {
            return NGCoreEntities.ScaleReworkOTPSListItems.SqlQuery("select * from ScaleReworkOTPSListItems where IsExpired=@p0 order by Id desc;", false).ToList<EFModel.ScaleReworkOTPSListItems>();
        }

        public List<EFModel.ScaleReworkOTPSListItems> RetrieveActiveScaleReworkOTPSForLineId(int lineId)
        {
            return NGCoreEntities.ScaleReworkOTPSListItems.SqlQuery("select * from ScaleReworkOTPSListItems where LineId=@p0 and IsExpired=@p1 order by Id desc;", lineId, false).ToList<EFModel.ScaleReworkOTPSListItems>();
        }

        public List<EFModel.ScaleReworkOTPSListItems> RetrieveScaleReworkOTPSForLineId(int lineId)
        {
            return NGCoreEntities.ScaleReworkOTPSListItems.SqlQuery("select * from ScaleReworkOTPSListItems where LineId=@p0 order by Id desc;", lineId).ToList<EFModel.ScaleReworkOTPSListItems>();
        }

        public EFModel.ScaleReworkOTPSListItems RetrieveLastOTPForLineId(int lineId)
        {
            return NGCoreEntities.ScaleReworkOTPSListItems.SqlQuery("select * from ScaleReworkOTPSListItems where LineId=@p0 and IsExpired=@p1 order by Id desc;", lineId, false).FirstOrDefault<EFModel.ScaleReworkOTPSListItems>();
        }

        public EFModel.ScaleReworkAccessUsers RetrieveScaleUserAccessByAccess(string access)
        {
            return NGCoreEntities.ScaleReworkAccessUsers.SqlQuery("select * from ScaleReworkAccessUsers where Access=@p0 and IsActive=@p1;", access,true).FirstOrDefault<EFModel.ScaleReworkAccessUsers>();
        }

        public EFModel.ScaleOTPS RetrieveScaleOTPByOTP(int otp)
        {
            return NGCoreEntities.ScaleOTPS.SqlQuery("select * from ScaleOTPS where OTP=@p0;", otp).FirstOrDefault<EFModel.ScaleOTPS>();
        }

        public void SetOTPExpired(int otp)
        {
            NGCoreEntities.Database.ExecuteSqlCommand("update ScaleReworkOTPS set IsExpired=@p0 where OTP=@p1;",true, otp);
        }

        public void deleteTodayProductionData(DateTime date)
        {
            //DbContext context = GetContextFor<EFModel.ProductionScreens>();
            NGCoreEntities.Database.ExecuteSqlCommand("Delete from ProductionScreens where Timestamp > @p0 ;", date);
            // NGCoreEntities.Database.SqlQuery<string>("Delete from ProductionScreens where Timestamp > '@p0'",date);
        }

        public List<EFModel.ProductionScreenListItems> GetProductionScreenListItemsForStartDate(DateTime date)
        {
            return NGCoreEntities.ProductionScreenListItems.SqlQuery("select * from ProductionScreenListItems where Timestamp >=@p0", date).ToList<EFModel.ProductionScreenListItems>();
        }

        public EFModel.ScaleRecordsHistory GetScaleRecordHistoryByPartNumberAndSerialNumber(string partNumber, string serialNumber)
        {
            return NGCoreEntities.ScaleRecordsHistory.SqlQuery("select * from ScaleRecordsHistory where SerialNumber=@p0 and PartNumber=@p1 order by Id desc;", serialNumber, partNumber).FirstOrDefault<EFModel.ScaleRecordsHistory>();
        }

        public List<EFModel.ScaleRecords> RetrieveScaleRecordsForDateFromTo(DateTime from, DateTime to)
        {
            return NGCoreEntities.ScaleRecords.SqlQuery("select * from ScaleRecords where Timestamp between @p0 and @p1;", from.Date, to.AddDays(1).Date).ToList<EFModel.ScaleRecords>();
        }

        public int CountScaleRecordsFromTo(DateTime from, DateTime to)
        {
            return NGCoreEntities.Database.SqlQuery<int>("select count(*) from ScaleRecords where Timestamp between @p0 and @p1;", from.Date, to.AddDays(1).Date).First();
        }

        public int CountScaleRecordsFromToLineId(DateTime from, DateTime to, int lineId)
        {
            return NGCoreEntities.Database.SqlQuery<int>("select count(*) from ScaleRecords where Timestamp between @p0 and @p1 and LineId=@p2;", from.Date, to.AddDays(1).Date, lineId).First();
        }

        public int CountScaleRecordsFromTodayLineId(DateTime from, int lineId)
        {
            var hour = DateTime.Now.Hour;
            if (hour >= 0 && hour <= 6)
            {
                from = from.AddDays(-1).Date;
            }  
            else
            {
                from = from.Date.AddHours(7); //7 AM
            }
            return NGCoreEntities.Database.SqlQuery<int>("select count(distinct(SerialNumber)) from ScaleRecords where Timestamp > @p0 and LineId=@p1 and SerialNumber!=@p2;", from, lineId,String.Empty).First();
        }

        public int CountTodayProducedForLineId(DateTime date, int lineId)
        {
            var hour = DateTime.Now.Hour;
            if(hour>=0&&hour<=6){
                date = date.AddDays(-1).Date;
            }            
            return NGCoreEntities.Database.SqlQuery<int>("select SUM(ActualQty) as Produced from ProductionScreens where Timestamp>@p0 and LineId=@p1;", date.Date, lineId).First();
        }

        public EFModel.ScaleReworksListItems RetrieveScaleReworkListItemBySerialNumber(string serialNumber)
        {
            return NGCoreEntities.ScaleReworksListItems.SqlQuery("select * from ScaleReworksListItems where SerialNumber=@p0 order by Id desc;", serialNumber).FirstOrDefault<EFModel.ScaleReworksListItems>();
        }

        public EFModel.ScaleRecordsListItems RetrieveScaleRecordListItemBySerialNumber(string serialNumber)
        {
            return NGCoreEntities.ScaleRecordsListItems.SqlQuery("select * from ScaleRecordsListItems where SerialNumber=@p0 order by Id desc;", serialNumber).FirstOrDefault<EFModel.ScaleRecordsListItems>();
        }

        public List<EFModel.ScaleRecordsListItems> RetrieveScaleRecordsListItemsOfSerialNumber(string serialNumber)
        {
            return NGCoreEntities.ScaleRecordsListItems.SqlQuery("select * from ScaleRecordsListItems where SerialNumber=@p0;", serialNumber).ToList<EFModel.ScaleRecordsListItems>();
        }

        public List<EFModel.ScaleReworksListItems> RetrieveScaleReworksListItemsOfSerialNumber(string serialNumber)
        {
            return NGCoreEntities.ScaleReworksListItems.SqlQuery("select * from ScaleReworksListItems where SerialNumber=@p0;", serialNumber).ToList<EFModel.ScaleReworksListItems>();
        }

        public void DefaultCreate<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class
        {
            CreateNew<TDataEntity>(Mapper.Map<TDataEntity>(entity));
        }
        public void DefaultUpdate<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class
        {
            UpdateEntity<TDataEntity>(Mapper.Map<TDataEntity>(entity));
        }
        public void DefaultDestroy<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class
        {
            DeleteEntity<TDataEntity>(Mapper.Map<TDataEntity>(entity));
        }

        public IEnumerable<T> Find<T>() where T : class
        {
            var entities = GetContextFor<T>();
            DbQuery<T> query = entities.Set<T>();
            return query.ToList();
        }

        public IEnumerable<TEntity> DefaultRetrieve<TEntity, TDataEntity>()
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class
        {
            return Mapper.Map<TEntity[]>(Find<TDataEntity>()).ToList();
        }

        void IDisposable.Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public TEntity DefaultCreateAndRetrieveEntity<TEntity, TDataEntity>(TEntity entity)
            where TEntity : DomainBase.DomainBase
            where TDataEntity : class
        {
            return Mapper.Map<TEntity>(CreateNewAndRetrieve<TDataEntity>(Mapper.Map<TDataEntity>(entity)));
        }
    }
}