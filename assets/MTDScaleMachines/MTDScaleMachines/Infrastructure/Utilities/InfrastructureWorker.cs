using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MTDScaleMachines.Infrastructure;
using MTDScaleMachines.DomainServices;
using Microsoft.Practices.Unity;

namespace MTDScaleMachines.Infrastructure
{
    public class InfrastructureWorker
    {
     private static bool _objectMapsInitialized = false;
        private static object _objectMapLock = new object();
        public InfrastructureWorker()
        {
            InitializeObjectMaps();
        }

        private static void InitializeObjectMaps()
        {
            lock (_objectMapLock)
            {
                if (!_objectMapsInitialized)
                {
                    Mapper.AddProfile(new DataToDomainProfile());
                    Mapper.AddProfile(new DomainToDataProfile());
                    _objectMapsInitialized = true;
                }
            }
        }

        public IUnityContainer RegisterDependencies(IUnityContainer container)
        {
            
            container.RegisterType<IEFBaseUnitFactory, EFBaseUnitFactory>();
            container.RegisterType<IProductionScreenListItemsRepository, ProductionScreenListItemsRepository>();            
            container.RegisterType<IAllLineListItemsRepository, AllLineListItemsRepository>();
            container.RegisterType<IUserListItemsRepository, UserListItemsRepository>();
            container.RegisterType<IScaleProductListItemsRepository, ScaleProductListItemsRepository>();
            container.RegisterType<IScaleRecordListItemsRepository, ScaleRecordListItemsRepository>();
            container.RegisterType<IScaleRecordRepository, ScaleRecordRepository>();
            container.RegisterType<IScaleProductRepository, ScaleProductRepository>();
            container.RegisterType<ILineScalePortListItemsRepository, LineScalePortListItemsRepository>();
            container.RegisterType<ILineScalePortsRepository, LineScalePortsRepository>();
            container.RegisterType<IParameterTypesRepository, ParameterTypesRepository>();
            container.RegisterType<IReworkRepository, ReworkRepository>();
            return container;
        }
    }
}
