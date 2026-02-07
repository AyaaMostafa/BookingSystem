using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Mapping
{
      public static class Mapper
    {
       private static readonly Dictionary<(Type Source, Type Destination), Delegate> _mappings = new Dictionary<(Type Source, Type Destination), Delegate>();
        public static void Register<TSource, TDestination>(Func<TSource, TDestination> mapFunc)
        { 
            _mappings[(typeof(TSource), typeof(TDestination))] = mapFunc; } 
        public static TDestination Map<TSource, TDestination>(TSource source) {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            var key = (typeof(TSource), typeof(TDestination));
            if (!_mappings.TryGetValue(key, out var map))
                throw new InvalidOperationException($"No mapping registered from {typeof(TSource)} to {typeof(TDestination)}."); 
            return ((Func<TSource, TDestination>)map)(source); 
        }
    }
}
