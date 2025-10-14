using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;
using AutoMapper;

namespace MTDScaleMachines.Infrastructure
{
    public abstract class ListItemRepositoryBaseBase
    {
        private static bool _objectMapInitialized = false;
        private static object _objectMapLock = new object();

        private static void InitializeObjectMaps()
        {
            lock (_objectMapLock)
            {
                if (!_objectMapInitialized)
                {
                    Mapper.AddProfile(new DataToDomainProfile());
                    Mapper.AddProfile(new DomainToDataProfile());
                }
            }
        }

        protected ListItemRepositoryBaseBase()
        {
            InitializeObjectMaps();
        }
    }
    public abstract class ListItemRepositoryBase<TEntity, TDataEntity> : ListItemRepositoryBaseBase
        where TDataEntity : class
        where TEntity : DomainBase.DomainBase
    {
        public virtual IEnumerable<TEntity> Retrieve(IEFBaseUnit efb)
        {
            if (efb == null) throw new ArgumentNullException("efb");
            return efb.DefaultRetrieve<TEntity, TDataEntity>();
        }
    }
}