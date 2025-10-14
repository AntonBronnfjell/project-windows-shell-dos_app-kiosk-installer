using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IReworkRepository:
        IRepositoryCreateOne<DomainBase.ScaleRework>,
        IRepositoryCreateOne<DomainBase.ScaleReworkIdentifier>,
        IRepositoryCreateOne<DomainBase.ScaleReworkOTP>,
        IRepositoryCreateOne<DomainBase.ScaleOTP>
    {
        void SetOTPExpired(int otp, IEFBaseUnit baseUnit);
        DomainBase.ScaleOTP RetrieveNewScaleOTP(IEFBaseUnit baseUnit);
        DomainBase.ScaleOTP RetrieveScaleOTPByOTP(int otp, IEFBaseUnit baseUnit);
        List<DomainBase.ScaleReworkOTPSListItem> RetrieveAllScaleReworkOTPListItems(IEFBaseUnit baseUnit);
        List<DomainBase.ScaleReworkOTPSListItem> RetrieveActiveScaleReworkOTPListItems(IEFBaseUnit baseUnit);
        List<DomainBase.ScaleReworkOTPSListItem> RetrieveActiveScaleReworkOTPSForLineId(int lineId, IEFBaseUnit baseUnit);
        List<DomainBase.ScaleReworkOTPSListItem> RetrieveScaleReworkOTPSForLineId(int lineId, IEFBaseUnit baseUnit);
        DomainBase.ScaleReworkOTPSListItem RetrieveLastOTPForLineId(int lineId, IEFBaseUnit baseUnit);
        DomainBase.ScaleReworkAccessUser RetrieveScaleUserAccessByAccess(string access, IEFBaseUnit baseUnit);
    }
}
