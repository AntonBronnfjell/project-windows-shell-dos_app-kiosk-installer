using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainBase;
using MTDScaleMachines.DomainServices;
using MTDScaleMachines.Infrastructure;
using System.IO;
using Newtonsoft.Json.Serialization;
using System.Diagnostics;

namespace MTDScaleMachines
{
    public class SMWorker
    {
        private IEFBaseUnitFactory _baseUnitFactory;
        private IScaleProductListItemsRepository _scaleProductListItemsRepository;
        private IScaleProductRepository _scaleProductRepository;
        private IScaleRecordListItemsRepository _scaleRecordListItemsRepository;
        private IScaleRecordRepository _scaleRecordRepository;
        private IAllLineListItemsRepository _allLineListItemsRepository;
        private IProductionScreenListItemsRepository _productionScreenListItemsRepository;
        private ILineScalePortListItemsRepository _lineScalePortListItemsRepository;
        private ILineScalePortsRepository _lineScalePortsRepository;
        private IUserListItemsRepository _usersListItemsRepository;
        private IParameterTypesRepository _parameterTypesRepository;
        private IReworkRepository _reworkRepository;
        private static string _SCALE_FILE_PATH = AppDomain.CurrentDomain.BaseDirectory + "\\ScaleRecords.txt";
        private static string _SCALE_REWORKS = AppDomain.CurrentDomain.BaseDirectory + "\\ScaleReworks.txt";
        private static string _LAST_SYNC_FILE = AppDomain.CurrentDomain.BaseDirectory + "\\LastSync.txt";

        public SMWorker(IEFBaseUnitFactory baseUnitFactory,
            IScaleProductListItemsRepository scaleProductListItemsRepository,
            IScaleProductRepository scaleProductRepository,
            IScaleRecordListItemsRepository scaleRecordListItemsRepository,
            IScaleRecordRepository scaleRecordRepository,
            IAllLineListItemsRepository allLineListItemsRepository,
            IProductionScreenListItemsRepository productionScreenListItemsRepository,
            ILineScalePortListItemsRepository lineScalePortsListItemsRepository,
            ILineScalePortsRepository lineScalePortsRepository,
            IParameterTypesRepository parameterTypesRepository,
            IReworkRepository reworkRepository,
            IUserListItemsRepository userListItemsRepository)
        {
            _baseUnitFactory = baseUnitFactory;
            _scaleProductListItemsRepository = scaleProductListItemsRepository;
            _scaleProductRepository = scaleProductRepository;
            _scaleRecordListItemsRepository = scaleRecordListItemsRepository;
            _allLineListItemsRepository = allLineListItemsRepository;
            _productionScreenListItemsRepository = productionScreenListItemsRepository;
            _usersListItemsRepository = userListItemsRepository;
            _scaleRecordRepository = scaleRecordRepository;
            _lineScalePortListItemsRepository = lineScalePortsListItemsRepository;
            _lineScalePortsRepository = lineScalePortsRepository;
            _parameterTypesRepository = parameterTypesRepository;
            _reworkRepository = reworkRepository;
        }

        public ApplicationServiceListResponse<ScaleRecord> GetScaleRecordsFromTo(DateTime from, DateTime to)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                return new ApplicationServiceListResponse<DomainBase.ScaleRecord>(ApplicationServiceResult.Success, _scaleRecordListItemsRepository.RetrieveScaleRecordsForDateFromTo(from, to, baseUnit));
            }
        }

        public ApplicationServiceResponse<int> CountScaleRecordsFromTo(DateTime from, DateTime to)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                return new ApplicationServiceResponse<int>(ApplicationServiceResult.Success, _scaleRecordListItemsRepository.CountScaleRecordsFromTo(from, to, baseUnit));
            }
        }

        public ApplicationServiceResponse<int> CountScaleRecordsFromToAndLineId(DateTime from, DateTime to, int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                return new ApplicationServiceResponse<int>(ApplicationServiceResult.Success, _scaleRecordListItemsRepository.CountScaleRecordsFromToLineId(from, to, lineId,baseUnit));
            }
        }

        public int CountTodayRecordsFromLineId(int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                var from = DateTime.Now;
                var hour = DateTime.Now.Hour;
                if (hour >= 0 && hour <= 6)
                {
                    from = from.AddDays(-1);
                }
                return _scaleRecordListItemsRepository.CountScaleRecordsFromTodayLineId(from.Date, lineId, baseUnit);
            }
        }

        public ApplicationServiceResponse WithTryCatchFunction(Func<ApplicationServiceResponse> func)
        {
            try
            {
                return func();
            }
            catch (Exception)
            {
                return new ApplicationServiceResponse(ApplicationServiceResult.Exception);
            }
        }

        public ApplicationServiceResponse WithTryCatchAction(Action action)
        {
            try
            {
                action();
                return new ApplicationServiceResponse(ApplicationServiceResult.Success);
            }
            catch (Exception)
            {
                return new ApplicationServiceResponse(ApplicationServiceResult.Exception);
            }
        }

        public ApplicationServiceListResponse<DomainBase.Line> GetAllLineListItems()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                //exclude Spindles area location 12
                return new ApplicationServiceListResponse<Line>(ApplicationServiceResult.Success, _allLineListItemsRepository.Retrieve(baseUnit).Where(x => x.OwnerId == 1&& x.LocationId!=12 && x.IsHJInteractive.Value==true).ToList());
            }
        }

        public ApplicationServiceResponse LineScalePort(LineScalePort entity, OperationOption operation)
        {
            return WithTryCatchAction(() =>
            {
                using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
                {
                    switch (operation)
                    {
                        case OperationOption.create: _lineScalePortsRepository.Create(entity, baseUnit); break;
                        case OperationOption.update: _lineScalePortsRepository.Update(entity, baseUnit); break;
                        default: throw new InvalidOperationException("operation");
                    }
                }
            });
        }

        public ApplicationServiceResponse<LineScalePort> GetLineScalePortByLineId(int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                return new ApplicationServiceResponse<LineScalePort>(ApplicationServiceResult.Success, _lineScalePortListItemsRepository.Retrieve(baseUnit).Where(x => x.LineId == lineId).FirstOrDefault());
            }
        }

        public ApplicationServiceResponse<bool> CARTScaleMachinesIsEnabled()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                var param = _parameterTypesRepository.RetrieveById(1, baseUnit);//1 means scale machines param
                if (param != null)
                {
                    if (param.IsEnabled)
                    {
                        return new ApplicationServiceResponse<bool>(ApplicationServiceResult.Success, true);
                    }
                }
                return new ApplicationServiceResponse<bool>(ApplicationServiceResult.Success, false);
            }
        }

        public ApplicationServiceListResponse<ScaleRecordTemporary> GetOfflineScaleRecords()
        {
            var results = new List<ScaleRecordTemporary>();
            try
            {
                if (File.Exists(_SCALE_FILE_PATH))
                {
                    using (StreamReader rw = new StreamReader(_SCALE_FILE_PATH, true))
                    {
                        while (!rw.EndOfStream)
                        {
                            results.Add(Newtonsoft.Json.JsonConvert.DeserializeObject<ScaleRecordTemporary>(rw.ReadLine()));
                        }
                    }
                }
                return new ApplicationServiceListResponse<ScaleRecordTemporary>(ApplicationServiceResult.Success, results);
            }
            catch (Exception ex)
            {
                return new ApplicationServiceListResponse<ScaleRecordTemporary>(ApplicationServiceResult.Exception, results);
            }
        }

        public ApplicationServiceResponse SaveOfflineScaleRecord(ScaleRecord entity, OperationOption operation)
        {
            try
            {
                Trace.TraceInformation("Saving offline: "+entity.ToString());
                Trace.Flush();
                ScaleRecordTemporary tmp = new ScaleRecordTemporary() { record = entity, option = operation };

                if (!File.Exists(_SCALE_FILE_PATH))
                {
                    Trace.TraceInformation("Offline file does not exists, attempting to create it: " + DateTime.Now);
                    Trace.Flush();
                    //File.Create(_SCALE_FILE_PATH);
                    using (FileStream fs = File.Create(_SCALE_FILE_PATH))
                    {
                        Byte[] emptyInfo = new UTF8Encoding(true).GetBytes("");
                        fs.Write(emptyInfo, 0, emptyInfo.Length);
                    }
                    Trace.TraceInformation("Offline file was created: " + DateTime.Now);
                    Trace.Flush();
                }
                File.AppendAllText(_SCALE_FILE_PATH, Newtonsoft.Json.JsonConvert.SerializeObject(tmp).Trim() + Environment.NewLine);

                //using (FileStream fs = new FileStream(@_SCALE_FILE_PATH, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                //{
                //    StreamWriter sw = new StreamWriter(fs);
                //    sw.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(tmp).Trim());                    
                //    sw.Flush();
                //}
                return new ApplicationServiceResponse(ApplicationServiceResult.Success);
            }
            catch (Exception ex)
            {
                Trace.TraceInformation("Error while saving offline: " + entity.ToString());
                Trace.Flush();
                return new ApplicationServiceResponse(ApplicationServiceResult.Exception);
            }
        }

        public ApplicationServiceResponse SaveOfflineScaleReworkRecord(ScaleRework entity, OperationOption operation)
        {
            try
            {
                Trace.TraceInformation("Saving rework offline: " + entity.ToString());
                Trace.Flush();
                ScaleReworkTemporary tmp = new ScaleReworkTemporary() { record = entity, option = operation };

                if (!File.Exists(_SCALE_REWORKS))
                {
                    Trace.TraceInformation("Offline file does not exists, attempting to create it: " + DateTime.Now);
                    Trace.Flush();
                    //File.Create(_SCALE_FILE_PATH);
                    using (FileStream fs = File.Create(_SCALE_REWORKS))
                    {
                        Byte[] emptyInfo = new UTF8Encoding(true).GetBytes("");
                        fs.Write(emptyInfo, 0, emptyInfo.Length);
                    }
                    Trace.TraceInformation("Offline file was created: " + DateTime.Now);
                    Trace.Flush();
                }
                File.AppendAllText(_SCALE_REWORKS, Newtonsoft.Json.JsonConvert.SerializeObject(tmp).Trim() + Environment.NewLine);

                //using (FileStream fs = new FileStream(@_SCALE_FILE_PATH, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                //{
                //    StreamWriter sw = new StreamWriter(fs);
                //    sw.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(tmp).Trim());                    
                //    sw.Flush();
                //}
                return new ApplicationServiceResponse(ApplicationServiceResult.Success);
            }
            catch (Exception ex)
            {
                Trace.TraceInformation("Error while saving rework offline: " + entity.ToString() +" Error: "+ex.Message+" : "+ex.InnerException);
                Trace.Flush();
                return new ApplicationServiceResponse(ApplicationServiceResult.Exception);
            }
        }

        public ApplicationServiceResponse ScaleRecord(ScaleRecord entity, OperationOption operation)
        {
            //return WithTryCatchAction(() =>
            // {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    Trace.TraceInformation("Sending record: " + entity.ToString());
                    Trace.Flush();
                    switch (operation)
                    {
                        case OperationOption.create:
                            {
                                _scaleRecordRepository.Create(entity, baseUnit);
                                _scaleRecordRepository.CreateScaleRecordHistory(AutoMapper.Mapper.Map<ScaleRecordHistory>(entity), baseUnit);
                            }; break;
                        case OperationOption.update: _scaleRecordRepository.Update(entity, baseUnit); break;
                        default: throw new InvalidOperationException("operation");
                    }
                    return new ApplicationServiceResponse(ApplicationServiceResult.Success);
                }
                //in order to cover offline save to file 
                catch (Exception)
                {
                    return SaveOfflineScaleRecord(entity, operation);
                }
            }
            // });
        }

        public ApplicationServiceResponse<ScaleRecord> RetrieveBySerialNumberAndPartNumber(string serialNumber, string partNumber)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                return new ApplicationServiceResponse<ScaleRecord>(ApplicationServiceResult.Success, AutoMapper.Mapper.Map<ScaleRecord>(_scaleRecordRepository.RetrieveByPartNumberAndSerialNumber(partNumber, serialNumber, baseUnit)));
            }
        }
        
        public void DeleteFile()
        {
            if (File.Exists(_SCALE_FILE_PATH))
            {
                File.Delete(_SCALE_FILE_PATH);
            }
        }

        public ApplicationServiceResponse ScaleProduct(ScaleProduct entity, OperationOption operation)
        {
            return WithTryCatchAction(() =>
            {
                using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
                {
                    switch (operation)
                    {
                        case OperationOption.create: _scaleProductRepository.Create(entity, baseUnit); break;
                        case OperationOption.update: _scaleProductRepository.Update(entity, baseUnit); break;
                        default: throw new InvalidOperationException("operation");
                    }
                }
            });
        }

        public ApplicationServiceResponse<User> ValidateOperation(string code)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                var user = _usersListItemsRepository.Retrieve(baseUnit).Where(x => x.Password.Equals(code, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault() as User;
                if (user != null)
                {
                    return new ApplicationServiceResponse<User>(ApplicationServiceResult.Success, user);
                }
                else
                {
                    return new ApplicationServiceResponse<User>(ApplicationServiceResult.PermissionDenied, null);
                }
            }
        }

        public ApplicationServiceListResponse<ProductionScreenListItem> CurrentProductionScreenLisItems()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    var today = DateTime.Now;
                    if((today.Hour >= 0) && (today.Hour <= 6))
                    {
                       today = today.AddDays(-1);
                    }
                    var todayStart = new DateTime(today.Year, today.Month, today.Day);
                    // var results = _productionScreenListItemsRepository.Retrieve(baseUnit).Where(x => x.Timestamp > todayStart).OrderByDescending(x => x.Id).ToList();
                    var results = _productionScreenListItemsRepository.GetProductionScreenListItemsForStartDate(todayStart, baseUnit);
                    return new ApplicationServiceListResponse<ProductionScreenListItem>(ApplicationServiceResult.Success, results);
                }
                catch (Exception ex)
                {
                    throw;
                   // return new ApplicationServiceListResponse<ProductionScreenListItem>(ApplicationServiceResult.Exception, new List<ProductionScreenListItem>());
                }
            }
        }

        public ApplicationServiceResponse<ProductionScreenListItem> CurrentProductionScreenListItem(int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                var currentProductionItem = _productionScreenListItemsRepository.Retrieve(baseUnit).OrderByDescending(x => x.Id).ToList().Where(x => x.LineId.Value == lineId).FirstOrDefault();
                if (currentProductionItem != null)
                {
                    return new ApplicationServiceResponse<ProductionScreenListItem>(ApplicationServiceResult.Success, currentProductionItem);
                }
                else
                {
                    return new ApplicationServiceResponse<ProductionScreenListItem>(ApplicationServiceResult.NotFound, null);
                }
            }
        }

        public ApplicationServiceListResponse<ScaleProduct> GetScaleproducts()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceListResponse<ScaleProduct>(ApplicationServiceResult.Success, _scaleProductListItemsRepository.RetrieveScaleProducts(baseUnit));
                }
                catch (Exception ex)
                {
                    return new ApplicationServiceListResponse<ScaleProduct>(ApplicationServiceResult.Exception, new List<ScaleProduct>());
                }
            }
        }

        public ApplicationServiceResponse<ScaleProduct> CurrentScaleProduct(string currentProductionModel)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {

                var scaleProduct = _scaleProductListItemsRepository.Retrieve(baseUnit).Where(x => x.Name.Equals(currentProductionModel, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if (scaleProduct != null)
                {
                    return new ApplicationServiceResponse<ScaleProduct>(ApplicationServiceResult.Success, scaleProduct);
                }
                else
                {
                    return new ApplicationServiceResponse<ScaleProduct>(ApplicationServiceResult.NotFound, null);
                }
            }
        }

        public ApplicationServiceListResponse<User> GetScaleWeightUsers()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                return new ApplicationServiceListResponse<User>(ApplicationServiceResult.Success, _usersListItemsRepository.Retrieve(baseUnit).Where(x => x.UserTypeId == 13).ToList());
            }
        }

        public int CountTodayProducedForLineId(int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                return _productionScreenListItemsRepository.CountTodayProducedForLineId(DateTime.Now.Date, lineId, baseUnit);
            }
        }

        #region Rework

        public ApplicationServiceListResponse<DomainBase.ScaleReworkOTPSListItem> RetrieveAllScaleReworkOTPListItems()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Success, _reworkRepository.RetrieveAllScaleReworkOTPListItems(baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Exception, new List<DomainBase.ScaleReworkOTPSListItem>());
                }
            }
        }

        public ApplicationServiceListResponse<DomainBase.ScaleReworkOTPSListItem> RetrieveActiveScaleReworkOTPListItems()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Success, _reworkRepository.RetrieveActiveScaleReworkOTPListItems(baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Exception, new List<DomainBase.ScaleReworkOTPSListItem>());
                }
            }
        }

        public ApplicationServiceListResponse<DomainBase.ScaleReworkOTPSListItem> RetrieveActiveScaleReworkOTPSForLineId(int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Success, _reworkRepository.RetrieveActiveScaleReworkOTPSForLineId(lineId,baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Exception, new List<DomainBase.ScaleReworkOTPSListItem>());
                }
            }
        }

        public ApplicationServiceListResponse<DomainBase.ScaleReworkOTPSListItem> RetrieveScaleReworkOTPSForLineId(int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Success, _reworkRepository.RetrieveScaleReworkOTPSForLineId(lineId, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceListResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Exception, new List<DomainBase.ScaleReworkOTPSListItem>());
                }
            }
        }

        public ApplicationServiceResponse<DomainBase.ScaleReworkOTPSListItem> RetrieveLastOTPForLineId(int lineId)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Success, _reworkRepository.RetrieveLastOTPForLineId(lineId, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceResponse<ScaleReworkOTPSListItem>(ApplicationServiceResult.Exception, new ScaleReworkOTPSListItem());
                }
            }
        }

        public ApplicationServiceResponse<DomainBase.ScaleReworkAccessUser> RetrieveScaleUserAccessByAccess(string access)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleReworkAccessUser>(ApplicationServiceResult.Success, _reworkRepository.RetrieveScaleUserAccessByAccess(access, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceResponse<ScaleReworkAccessUser>(ApplicationServiceResult.Exception, new ScaleReworkAccessUser());
                }
            }
        }

        public ApplicationServiceResponse<DomainBase.ScaleOTP> RetrieveScaleOTPByOTP(int otp)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleOTP>(ApplicationServiceResult.Success, _reworkRepository.RetrieveScaleOTPByOTP(otp, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceResponse<ScaleOTP>(ApplicationServiceResult.Exception, new ScaleOTP());
                }
            }
        }

        public ApplicationServiceResponse<DomainBase.ScaleOTP> RetrieveNewScaleOTP()
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleOTP>(ApplicationServiceResult.Success, _reworkRepository.RetrieveNewScaleOTP(baseUnit));
                }
                catch (Exception ex)
                {
                    Trace.TraceInformation("Error gen ScaleOTP: " + ex.Message + " " + ex.InnerException);
                    return new ApplicationServiceResponse<ScaleOTP>(ApplicationServiceResult.Exception, new ScaleOTP());
                }
            }
        }
        public ApplicationServiceResponse<DomainBase.ScaleRework> CreateScaleRework(DomainBase.ScaleRework entity)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleRework>(ApplicationServiceResult.Success, _reworkRepository.CreateAndReturn(entity, baseUnit));
                }
                catch (Exception ex)
                {
                    Trace.TraceInformation("Error al guardar rework..."+ex.Message+" : "+ex.InnerException);
                    Trace.Flush();
                    SaveOfflineScaleReworkRecord(entity, OperationOption.create);
                    return new ApplicationServiceResponse<ScaleRework>(ApplicationServiceResult.Exception, new ScaleRework());
                }
            }
        }

        public ApplicationServiceResponse<DomainBase.ScaleReworkIdentifier> CreateScaleReworkIdentifier(DomainBase.ScaleReworkIdentifier entity)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleReworkIdentifier>(ApplicationServiceResult.Success, _reworkRepository.CreateAndReturn(entity, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceResponse<ScaleReworkIdentifier>(ApplicationServiceResult.Exception, new ScaleReworkIdentifier());
                }
            }
        }

        public ApplicationServiceResponse<DomainBase.ScaleReworkOTP> CreateScaleReworkOTP(DomainBase.ScaleReworkOTP entity)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleReworkOTP>(ApplicationServiceResult.Success, _reworkRepository.CreateAndReturn(entity, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceResponse<ScaleReworkOTP>(ApplicationServiceResult.Exception, new ScaleReworkOTP());
                }
            }
        }

        public ApplicationServiceResponse<DomainBase.ScaleOTP> CreateScaleOTP(DomainBase.ScaleOTP entity)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceResponse<ScaleOTP>(ApplicationServiceResult.Success, _reworkRepository.CreateAndReturn(entity, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceResponse<ScaleOTP>(ApplicationServiceResult.Exception, new ScaleOTP());
                }
            }
        }

        public ApplicationServiceResponse SetOTPExpired(int otp)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    _reworkRepository.SetOTPExpired(otp,baseUnit);
                    return new ApplicationServiceResponse(ApplicationServiceResult.Success);
                }
                catch (Exception)
                {
                    return new ApplicationServiceResponse(ApplicationServiceResult.Exception);
                }
            }
        }

        public ApplicationServiceListResponse<DomainBase.ScaleRecordsListItem> RetrieveScaleRecordListItemBySerialNumber(string serialNumber)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceListResponse<ScaleRecordsListItem>(ApplicationServiceResult.Success, _scaleRecordListItemsRepository.RetrieveScaleRecordListItemBySerialNumber(serialNumber, baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceListResponse<ScaleRecordsListItem>(ApplicationServiceResult.Exception, new List<DomainBase.ScaleRecordsListItem>());
                }
            }
        }

        public ApplicationServiceListResponse<DomainBase.ScaleReworksListItem> RetrieveScaleReworksListItemsOfSerialNumber(string serialNumber)
        {
            using (var baseUnit = _baseUnitFactory.CreateEFBaseUnit())
            {
                try
                {
                    return new ApplicationServiceListResponse<ScaleReworksListItem>(ApplicationServiceResult.Success, _scaleRecordListItemsRepository.RetrieveScaleReworksListItemsOfSerialNumber(serialNumber,baseUnit));
                }
                catch (Exception)
                {
                    return new ApplicationServiceListResponse<ScaleReworksListItem>(ApplicationServiceResult.Exception, new List<DomainBase.ScaleReworksListItem>());
                }
            }
        }

        #endregion
    }
}
