using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Common.Mappings
{
    public class MappingProfile
    {
        public MappingProfile() {

            ApplyMappingsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public void ApplyMappingsFromAssembly(Assembly assembly)
        {
            var mapFromType = typeof(IMapFrom<>);
            var mappingMethodName = nameof(IMapFrom<object>.Mapping);
            bool HasInterface(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == mapFromType;
            var types = assembly.GetExportedTypes().Where(t => t.GetInterfaces().Any(HasInterface)).ToList();

            var argumentTypes = new Type[] { typeof(Profile) };

            foreach ( var type in types)
            {
                var instance = Activator.CreateInstance(type);
                var methodinfo = type.GetMethod(mappingMethodName);

                if(methodinfo != null)
                {
                    methodinfo.Invoke(instance, new object[] { this });
                }

                else
                {
                    var interfaces = type.GetInterfaces().Where(HasInterface).ToList();

                    if(interfaces.Count > 0)
                    {
                        foreach ( var @interface in interfaces)
                        {
                            var interfaceMethodInfo = @interface.GetMethod(mappingMethodName, argumentTypes);
                            interfaceMethodInfo?.Invoke(instance, new object[] { this });
                        }
                    }
                }
            }
        }
    }
}
