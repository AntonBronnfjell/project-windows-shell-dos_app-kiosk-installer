using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainBase;

namespace MTDScaleMachines.Infrastructure
{
    public class DataToDomainProfile : Profile
    {
        public override string ProfileName
        {
            get
            {
                return GetType().Name;
            }
        }

        protected override void Configure()
        {
           
            Mapper.CreateMap<EFModel.Areas, Area>();
            Mapper.CreateMap<EFModel.Line, Line>()
                .ForMember(d => d.NameE, o => o.MapFrom(s => s.Name));//EFBUG
           
            Mapper.CreateMap<EFModel.ProductionScreenListItems, ProductionScreenListItem>();
           
            Mapper.CreateMap<EFModel.Line, Line>()
                .ForMember(d => d.Area, o => o.Ignore());
            //This is because EFModel map the className and properties 
            //and they can not be exactly the same, Ambiguous terms in CLR as result can happen
            //tweak is change only one property name :)
            // Jose from the past
            Mapper.CreateMap<EFModel.Users, User>()
                .ForMember(d => d.FullName, o => o.Ignore()); //TODO ignore some mappings later.. like password etc..

            Mapper.CreateMap<EFModel.ScaleRecords, ScaleRecord>();
            Mapper.CreateMap<EFModel.ScaleProducts, ScaleProduct>();
            Mapper.CreateMap<EFModel.ScaleRecordsHistory, ScaleRecordHistory>();
            Mapper.CreateMap<EFModel.LineScalePorts, LineScalePort>();
            Mapper.CreateMap<EFModel.ParameterTypes, ParameterType>();

            Mapper.CreateMap<EFModel.ScaleReworkAccessUsers, ScaleReworkAccessUser>();
            Mapper.CreateMap<EFModel.ScaleReworkIdentifiers, ScaleReworkIdentifier>();
            Mapper.CreateMap<EFModel.ScaleReworkOTPS, ScaleReworkOTP>();
            Mapper.CreateMap<EFModel.ScaleReworkOTPSListItems, ScaleReworkOTPSListItem>();
            Mapper.CreateMap<EFModel.ScaleReworks, ScaleRework>();
            Mapper.CreateMap<EFModel.ScaleOTPS, ScaleOTP>();

            Mapper.CreateMap<EFModel.ScaleRecordsListItems, DomainBase.ScaleRecordsListItem>();
            Mapper.CreateMap<EFModel.ScaleReworksListItems, ScaleReworksListItem>();            

            //map map
            Mapper.CreateMap<EFModel.ScaleRecordsHistory, ScaleRecord>();
        }
    }
}