using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class ReworkRepository:IReworkRepository
    {
        private static object _lockObject = new object();

        public DomainBase.ScaleRework CreateAndReturn(DomainBase.ScaleRework theEntity, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultCreateAndRetrieveEntity<DomainBase.ScaleRework, EFModel.ScaleReworks>(theEntity);
        }

        public DomainBase.ScaleReworkIdentifier CreateAndReturn(DomainBase.ScaleReworkIdentifier theEntity, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultCreateAndRetrieveEntity<DomainBase.ScaleReworkIdentifier, EFModel.ScaleReworkIdentifiers>(theEntity);
        }

        public DomainBase.ScaleReworkOTP CreateAndReturn(DomainBase.ScaleReworkOTP theEntity, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultCreateAndRetrieveEntity<DomainBase.ScaleReworkOTP, EFModel.ScaleReworkOTPS>(theEntity);
        }

        public DomainBase.ScaleOTP CreateAndReturn(DomainBase.ScaleOTP theEntity, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultCreateAndRetrieveEntity<DomainBase.ScaleOTP, EFModel.ScaleOTPS>(theEntity);
        }

        public DomainBase.ScaleOTP RetrieveScaleOTPByOTP(int otp, IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<DomainBase.ScaleOTP>(baseUnit.RetrieveScaleOTPByOTP(otp));
        }

        public List<DomainBase.ScaleReworkOTPSListItem> RetrieveAllScaleReworkOTPListItems(IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleReworkOTPSListItem>>(baseUnit.RetrieveAllScaleReworkOTPListItems()).ToList();
        }

        public List<DomainBase.ScaleReworkOTPSListItem> RetrieveActiveScaleReworkOTPListItems(IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleReworkOTPSListItem>>(baseUnit.RetrieveActiveScaleReworkOTPListItems()).ToList();
        }

        public List<DomainBase.ScaleReworkOTPSListItem> RetrieveActiveScaleReworkOTPSForLineId(int lineId, IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleReworkOTPSListItem>>(baseUnit.RetrieveActiveScaleReworkOTPSForLineId(lineId)).ToList();
        }

        public List<DomainBase.ScaleReworkOTPSListItem> RetrieveScaleReworkOTPSForLineId(int lineId, IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleReworkOTPSListItem>>(baseUnit.RetrieveScaleReworkOTPSForLineId(lineId)).ToList();
        }

        public DomainBase.ScaleReworkOTPSListItem RetrieveLastOTPForLineId(int lineId, IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<DomainBase.ScaleReworkOTPSListItem>(baseUnit.RetrieveLastOTPForLineId(lineId));
        }

        public DomainBase.ScaleReworkAccessUser RetrieveScaleUserAccessByAccess(string access, IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<DomainBase.ScaleReworkAccessUser>(baseUnit.RetrieveScaleUserAccessByAccess(access));
        }

        public void SetOTPExpired(int otp, IEFBaseUnit baseUnit)
        {
            baseUnit.SetOTPExpired(otp);
        }
        
        public DomainBase.ScaleOTP RetrieveNewScaleOTP(IEFBaseUnit baseUnit)
        {
            lock (_lockObject)
            {
                Random r = new Random();
                var newScaleOTP = new DomainBase.ScaleOTP();
                var shouldContinue = true;
                while (shouldContinue)
                {
                    int o = r.Next(100000, Int32.MaxValue);
                    var exists = RetrieveScaleOTPByOTP(o, baseUnit);
                    if (exists == null)
                    {
                        shouldContinue = false;
                        newScaleOTP.OTP = o;
                        newScaleOTP = CreateAndReturn(newScaleOTP, baseUnit);
                    }
                }
                return newScaleOTP;
            }
        }

    }
}
