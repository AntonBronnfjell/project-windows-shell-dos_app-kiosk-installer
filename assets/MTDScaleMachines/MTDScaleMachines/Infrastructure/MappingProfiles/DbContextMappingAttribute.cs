using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.Infrastructure
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DbContextMappingAttribute : Attribute
    {
        public Type DbContextType { get; private set; }

        public DbContextMappingAttribute(Type dbContextType)
        {
            DbContextType = dbContextType;
        }
    }
}