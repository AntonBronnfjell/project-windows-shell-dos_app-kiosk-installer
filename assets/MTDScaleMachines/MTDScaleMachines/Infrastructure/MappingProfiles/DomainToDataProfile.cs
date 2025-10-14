using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainBase;

namespace MTDScaleMachines.Infrastructure
{
    public class DomainToDataProfile : Profile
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
            Mapper.CreateMap<Line, EFModel.Line>();
            Mapper.CreateMap<User, EFModel.Users>();//TODO ignore some mappings later...
            Mapper.CreateMap<ScaleRecord, EFModel.ScaleRecords>();
            Mapper.CreateMap<ScaleProduct, EFModel.ScaleProducts>();
            Mapper.CreateMap<LineScalePort, EFModel.LineScalePorts>();
            Mapper.CreateMap<ScaleRecordHistory, EFModel.ScaleRecordsHistory>();
            Mapper.CreateMap<ParameterType, EFModel.ParameterTypes>();
            //map domain to domain 
            Mapper.CreateMap<ScaleRecord, ScaleRecordHistory>();

            Mapper.CreateMap<ScaleRework, EFModel.ScaleReworks>();
            Mapper.CreateMap<ScaleReworkAccessUser, EFModel.ScaleReworkAccessUsers>();
            Mapper.CreateMap<ScaleReworkIdentifier, EFModel.ScaleReworkIdentifiers>();
            Mapper.CreateMap<ScaleReworkOTP, EFModel.ScaleReworkOTPS>();
            Mapper.CreateMap<DomainBase.ScaleOTP, EFModel.ScaleOTPS>();
        }
    }
}