using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EA.NetDevPack.Utilities
{
    public class MapData
    {
        public static void MapDataOptions(object source, object target)
        {
            if (source == null || target == null) return;

            Type sourceType = source.GetType();
            Type targetType = target.GetType();

            for (int i = 1; i <= 100; i++)
            {
                string propName = $"DataOption{i}";

                PropertyInfo sourceProp = sourceType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
                PropertyInfo targetProp = targetType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);

                // nếu không tồn tại property thì bỏ qua
                if (sourceProp == null || targetProp == null) continue;

                if (!sourceProp.CanRead || !targetProp.CanWrite) continue;

                object value = sourceProp.GetValue(source);

                // nếu source null → giữ nguyên target
                if (value == null) continue;

                try
                {
                    Type targetTypeProp = Nullable.GetUnderlyingType(targetProp.PropertyType) ?? targetProp.PropertyType;

                    if (targetTypeProp.IsAssignableFrom(value.GetType()))
                    {
                        targetProp.SetValue(target, value);
                    }
                    else
                    {
                        object convertedValue = Convert.ChangeType(value, targetTypeProp);
                        targetProp.SetValue(target, convertedValue);
                    }
                }
                catch
                {
                    // bỏ qua nếu lỗi convert
                }
            }
        }
    }
    public class MapSelect<TSource, TTarget>
    {
        static List<string> GetKeys<T>()
        {
            return GetKeys(typeof(T), null);
        }

        // Overloaded method for recursion
        static List<string> GetKeys(Type type, string parent)
        {
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var keys = new List<string>();

            foreach (var property in properties)
            {
                var propertyName = string.IsNullOrEmpty(parent) ? property.Name : $"{parent}.{property.Name}";
                keys.Add(propertyName);

                // Recursively get keys for child properties
                if (property.PropertyType.IsClass && property.PropertyType != typeof(string))
                {
                    keys.AddRange(GetKeys(property.PropertyType, propertyName));
                }
            }

            return keys;
        }
        private static void MapChild(object sourceChild, object targetChild)
        {
            var sourceChildType = sourceChild.GetType();
            var targetChildType = targetChild.GetType();

            var sourceProperties = sourceChildType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var targetProperties = targetChildType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var sourceProperty in sourceProperties)
            {
                var targetProperty = targetProperties.FirstOrDefault(p => p.Name.Equals(sourceProperty.Name, StringComparison.OrdinalIgnoreCase));
                var value = sourceProperty.GetValue(sourceChild);
                if (targetProperty != null && targetProperty.CanWrite)
                {
                    targetProperty.SetValue(targetChild, value);
                }
            }
        }
        public static TTarget MapToObject<TTarget>(TSource? source) where TTarget : new()
        {
            if (source == null) return new TTarget();
            var targetProperties = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var keys = GetKeys<TTarget>();
            var target = Activator.CreateInstance<TTarget>();
            foreach (var key in keys)
            {
                var sourceProperty = typeof(TSource).GetProperty(key, BindingFlags.Public | BindingFlags.Instance);
                var targetProperty = targetProperties.FirstOrDefault(p => p.Name.Equals(key, StringComparison.OrdinalIgnoreCase));

                if (sourceProperty != null && targetProperty != null && targetProperty.CanWrite == true)
                {
                    var value = sourceProperty.GetValue(source);
                    
                    if (sourceProperty.CustomAttributes.FirstOrDefault()?.AttributeType?.IsClass == true && sourceProperty.PropertyType != typeof(string))
                    {

                        // Handle child model mapping
                        //var childTarget = Activator.CreateInstance(targetProperty.PropertyType);
                        //MapChild(value, childTarget); // Map child model
                        //targetProperty.SetValue(target, childTarget);
                    }
                    else
                    {
                        targetProperty.SetValue(target, value);
                    }
                }
                else
                {
                    Console.WriteLine($"Warning: Property '{key}' not found in source or target model.");
                }
            }
            return target;
        }
        public static List<TTarget> MapToList<TSource>(IEnumerable<TSource>? sources)
        {
            if (sources == null) return new List<TTarget>();
            var targetProperties = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var keys = GetKeys<TTarget>();
            return sources.Select(source =>
            {
                var target = Activator.CreateInstance<TTarget>();
                foreach (var key in keys)
                {
                    var sourceProperty = typeof(TSource).GetProperty(key, BindingFlags.Public | BindingFlags.Instance);
                    var targetProperty = targetProperties.FirstOrDefault(p => p.Name.Equals(key, StringComparison.OrdinalIgnoreCase));

                    if (sourceProperty != null && targetProperty != null)
                    {
                        var value = sourceProperty.GetValue(source);
                        if (sourceProperty.CustomAttributes.FirstOrDefault()?.AttributeType?.IsClass == true && sourceProperty.PropertyType != typeof(string))
                        {
                            // Handle child model mapping
                            var childTarget = Activator.CreateInstance(targetProperty.PropertyType);
                            MapChild(value, childTarget); // Map child model
                            targetProperty.SetValue(target, childTarget);
                        }
                        else
                        {
                            targetProperty.SetValue(target, value);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Warning: Property '{key}' not found in source or target model.");
                    }
                }
                return target;
            }).ToList();
        }
        public static ICollection<TTarget> MapToCollection<TSource>(List<TSource>? sources)
        {
            if (sources == null) return new List<TTarget>();
            var targetProperties = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var keys = GetKeys<TTarget>();
            return sources.Select(source =>
            {
                var target = Activator.CreateInstance<TTarget>();
                foreach (var key in keys)
                {
                    var sourceProperty = typeof(TSource).GetProperty(key, BindingFlags.Public | BindingFlags.Instance);
                    var targetProperty = targetProperties.FirstOrDefault(p => p.Name.Equals(key, StringComparison.OrdinalIgnoreCase));

                    if (sourceProperty != null && targetProperty != null)
                    {
                        var value = sourceProperty.GetValue(source);
                        if (sourceProperty.CustomAttributes.FirstOrDefault()?.AttributeType?.IsClass == true && sourceProperty.PropertyType != typeof(string))
                        {
                            // Handle child model mapping
                            var childTarget = Activator.CreateInstance(targetProperty.PropertyType);
                            MapChild(value, childTarget); // Map child model
                            targetProperty.SetValue(target, childTarget);
                        }
                        else
                        {
                            targetProperty.SetValue(target, value);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Warning: Property '{key}' not found in source or target model.");
                    }
                }
                return target;
            }).ToList();
        }
        public static List<TTarget> MapToList<TSource>(List<TSource>? sources)
        {
            if (sources == null) return new List<TTarget>();
            var targetProperties = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var keys = GetKeys<TTarget>();
            return sources.Select(source =>
            {
                var target = Activator.CreateInstance<TTarget>();
                foreach (var key in keys)
                {
                    //var sourceProperty = typeof(TSource).GetProperty(key, BindingFlags.Public | BindingFlags.Instance);
                    //StringComparison.Ordinal để chọn chính xác.
                    var sourceProperty = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance).FirstOrDefault(p => p.Name.Equals(key, StringComparison.Ordinal));

                    var targetProperty = targetProperties.FirstOrDefault(p => p.Name.Equals(key, StringComparison.OrdinalIgnoreCase));

                    if (sourceProperty != null && targetProperty != null && targetProperty.CanWrite == true)
                    {
                        var value = sourceProperty.GetValue(source);
                        if (sourceProperty.CustomAttributes.FirstOrDefault()?.AttributeType?.IsClass == true && sourceProperty.PropertyType != typeof(string))
                        {
                            // Handle child model mapping
                            //var childTarget = Activator.CreateInstance(targetProperty.PropertyType);
                            //MapChild(value, childTarget); // Map child model
                            //targetProperty.SetValue(target, childTarget);
                        }
                        else
                        {
                            targetProperty.SetValue(target, value);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Warning: Property '{key}' not found in source or target model.");
                    }
                }
                return target;
            }).ToList();
        }
    }

    public static class ObjectMapper<TSource, TTarget>
    {
        private static void TrySetValue(object target, PropertyInfo targetProp, object? sourceValue, Type sourceType)
        {
            if (sourceValue == null)
            {
                // Không set nếu target là value type không nullable
                if (Nullable.GetUnderlyingType(targetProp.PropertyType) == null &&
                    targetProp.PropertyType.IsValueType)
                    return;

                targetProp.SetValue(target, null);
                return;
            }

            // Trường hợp nullable -> non-nullable (ví dụ Guid? -> Guid)
            if (Nullable.GetUnderlyingType(sourceType) != null &&
                Nullable.GetUnderlyingType(sourceType) == targetProp.PropertyType)
            {
                targetProp.SetValue(target, Convert.ChangeType(sourceValue, targetProp.PropertyType));
            }
            // Trường hợp kiểu giống nhau hoặc có thể gán
            else if (targetProp.PropertyType.IsAssignableFrom(sourceType))
            {
                targetProp.SetValue(target, sourceValue);
            }
            else
            {
                // Cố gắng convert kiểu đơn giản
                try
                {
                    var converted = Convert.ChangeType(sourceValue, targetProp.PropertyType);
                    targetProp.SetValue(target, converted);
                }
                catch
                {
                    Console.WriteLine($"⚠️ Không thể set giá trị cho '{targetProp.Name}'");
                }
            }
        }
        public static List<TTarget> MapToList<TTarget>(List<TSource>? sources) where TTarget : new()
        {
            if (sources == null) return new List<TTarget>();

            var sourceProps = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var targetProps = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var result = new List<TTarget>();

            foreach (var source in sources)
            {
                var target = new TTarget();

                foreach (var targetProp in targetProps)
                {
                    if (!targetProp.CanWrite) continue;

                    var sourceProp = sourceProps.FirstOrDefault(p =>
                        p.Name.Equals(targetProp.Name, StringComparison.OrdinalIgnoreCase));

                    if (sourceProp == null) continue;

                    var sourceValue = sourceProp.GetValue(source);
                    TrySetValue(target, targetProp, sourceValue, sourceProp.PropertyType);
                }

                result.Add(target);
            }

            return result;
        }
        public static ICollection<TTarget> MapToCollection<TTarget>(List<TSource>? sources) where TTarget : new()
        {
            if (sources == null) return new List<TTarget>();

            var sourceProps = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var targetProps = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var result = new List<TTarget>();

            foreach (var source in sources)
            {
                var target = new TTarget();

                foreach (var targetProp in targetProps)
                {
                    if (!targetProp.CanWrite) continue;

                    var sourceProp = sourceProps.FirstOrDefault(p =>
                        p.Name.Equals(targetProp.Name, StringComparison.OrdinalIgnoreCase));

                    if (sourceProp == null) continue;

                    var sourceValue = sourceProp.GetValue(source);
                    TrySetValue(target, targetProp, sourceValue, sourceProp.PropertyType);
                }

                result.Add(target);
            }

            return result;
        }
        public static List<TTarget> MapToList<TTarget>(IEnumerable<TSource>? sources) where TTarget : new()
        {
            if (sources == null) return new List<TTarget>();

            var sourceType = typeof(TSource);
            var targetType = typeof(TTarget);
            var sourceProps = sourceType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var targetProps = targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var results = new List<TTarget>();

            foreach (var source in sources)
            {
                var target = new TTarget();

                foreach (var targetProp in targetProps)
                {
                    if (!targetProp.CanWrite) continue;

                    var sourceProp = sourceProps.FirstOrDefault(p =>
                        p.Name.Equals(targetProp.Name, StringComparison.OrdinalIgnoreCase));

                    if (sourceProp == null) continue;

                    var sourceValue = sourceProp.GetValue(source);
                    TrySetValue(target, targetProp, sourceValue, sourceProp.PropertyType);
                }

                results.Add(target);
            }

            return results;
        }
        public static TTarget MapToObject<TTarget>(TSource? source) where TTarget : new()
        {
            if (source == null) return new TTarget();

            var sourceProps = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var targetProps = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var target = new TTarget();

            foreach (var targetProp in targetProps)
            {
                if (!targetProp.CanWrite) continue;

                var sourceProp = sourceProps.FirstOrDefault(p =>
                    p.Name.Equals(targetProp.Name, StringComparison.OrdinalIgnoreCase));

                if (sourceProp == null) continue;

                var sourceValue = sourceProp.GetValue(source);
                TrySetValue(target, targetProp, sourceValue, sourceProp.PropertyType);
            }

            return target;
        }

        private static bool IsSimpleType(Type type)
        {
            return type.IsPrimitive ||
                   type.IsEnum ||
                   type == typeof(string) ||
                   type == typeof(decimal) ||
                   type == typeof(DateTime) ||
                   type == typeof(Guid) ||
                   type == typeof(TimeSpan);
        }

        private static bool IsCollectionType(Type type)
        {
            return typeof(System.Collections.IEnumerable).IsAssignableFrom(type) && type != typeof(string);
        }
    }
}
