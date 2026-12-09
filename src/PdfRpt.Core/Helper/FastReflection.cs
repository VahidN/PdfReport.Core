using System.Collections.Concurrent;

namespace PdfRpt.Core.Helper;

/// <summary>
///     Fast property access, using Reflection.Emit.
/// </summary>
public sealed class FastReflection
{
    /// <summary>
    ///     It's a lazy loaded thread-safe singleton.
    /// </summary>
    private static readonly Lazy<FastReflection> _instance = new(() => new FastReflection(),
        LazyThreadSafetyMode.ExecutionAndPublication);

    // 'GetOrAdd' call on the dictionary is not thread safe and we might end up creating the GetterInfo more than
    // once. To prevent this Lazy<> is used. In the worst case multiple Lazy<> objects are created for multiple
    // threads but only one of the objects succeeds in creating a GetterInfo.
    private readonly ConcurrentDictionary<Type, Lazy<List<GetterInfo>>> _gettersCache = new();

    private FastReflection()
    {
    }

    /// <summary>
    ///     Singleton instance of FastReflection.
    /// </summary>
    public static FastReflection Instance { get; } = _instance.Value;

    /// <summary>
    ///     Fast property access, using Reflection.Emit.
    /// </summary>
    public IList<GetterInfo> GetGetterDelegates(Type inType)
    {
        var getterDelegates = _gettersCache.GetOrAdd(inType, type => new Lazy<List<GetterInfo>>(() =>
        {
            var gettersList = new List<GetterInfo>();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var index = 0;

            foreach (var property in properties)
            {
                var getterDelegate = createGetterPropertyDelegate(type, property, index);
                index++;

                if (getterDelegate is null)
                {
                    continue;
                }

                var info = new GetterInfo
                {
                    Name = property.Name,
                    GetterFunc = getterDelegate,
                    PropertyType = property.PropertyType,
                    MemberInfo = property
                };

                gettersList.Add(info);
            }

            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                var getterDelegate = createGetterFieldDelegate(type, field);

                if (getterDelegate is null)
                {
                    continue;
                }

                var info = new GetterInfo
                {
                    Name = field.Name,
                    GetterFunc = getterDelegate,
                    PropertyType = field.FieldType,
                    MemberInfo = field
                };

                gettersList.Add(info);
            }

            return gettersList;
        }));

        return getterDelegates.Value;
    }

    private static Func<object, object> createGetterFieldDelegate(Type type, FieldInfo fieldInfo)
    {
        var instanceParam = Expression.Parameter(typeof(object), name: "instance");
        var field = Expression.Field(Expression.TypeAs(instanceParam, type), fieldInfo);
        var convertField = Expression.TypeAs(field, typeof(object));

        return Expression.Lambda<Func<object, object>>(convertField, instanceParam).Compile();
    }

    private static Func<object, object> createGetterPropertyDelegate(Type type, PropertyInfo propertyInfo, int index)
    {
#if NET40
        var getMethod = propertyInfo.GetGetMethod();
#else
        var getMethod = propertyInfo.GetMethod;
#endif
        if (getMethod == null)
        {
            throw new InvalidOperationException($"Couldn't get the GetMethod of {type}");
        }

        var hasParameter = getMethod.GetParameters().Length != 0;

        var instanceParam = Expression.Parameter(typeof(object), name: "instance");

        var getterExpression = Expression.Convert(
            hasParameter
                ? Expression.Call(Expression.Convert(instanceParam, type), getMethod, Expression.Constant(index))
                : Expression.Call(Expression.Convert(instanceParam, type), getMethod), typeof(object));

        return Expression.Lambda<Func<object, object>>(getterExpression, instanceParam).Compile();
    }
}
