using System.Reflection;

namespace Extension.Tool.Services;

public class Transfomer : ITransformer
{
    private TransformerConfig _transformerConfig; 
    public Transfomer(TransformerConfig transformerConfig)
    {
        _transformerConfig = transformerConfig;
    }
    public TDestination Transform<TSource, TDestination>(TSource source) where TDestination : new()
    {
        if (_transformerConfig._customTransformers
            .TryGetValue((typeof(TSource), typeof(TDestination)), out var mapFunc))
        {
            return ((Func<TSource,TDestination>)mapFunc)(source);
        }

        try
        {
            TDestination destination = new TDestination();

            PropertyInfo [] sourceProps = typeof(TSource)
                .GetProperties();

            PropertyInfo[] destProps = typeof(TDestination)
                .GetProperties();

            foreach (PropertyInfo sourceProp in sourceProps)
            {
                PropertyInfo? destProp = destProps.
                    FirstOrDefault(x => x.Name == sourceProp.Name);
                if (destProp != null && destProp.CanWrite)
                {
                    object? sourceValue = sourceProp.GetValue(source);
                    
                    if (sourceValue == null)
                    {
                        destProp.SetValue(destination, null);
                    }
                    else if (sourceProp.PropertyType == destProp.PropertyType)
                    {
                        // Same type - direct assignment
                        destProp.SetValue(destination, sourceValue);
                    }
                    else if (!IsPrimitiveType(sourceProp.PropertyType) && !IsPrimitiveType(destProp.PropertyType))
                    {
                        // Both complex types - recursively transform
                        object? result = TransformNested(sourceProp.PropertyType, destProp.PropertyType, sourceValue);
                        destProp.SetValue(destination, result);
                    }
                }
            }

            return destination;
        }
        catch (Exception ex)
        {
            throw new TransformationException("An error occurred during transformation.", ex);
        }
    }

    private object? TransformNested(Type sourceType, Type destType, object sourceValue)
    {
        MethodInfo? method = GetType().GetMethod("Transform", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        MethodInfo? genericMethod = method?.MakeGenericMethod(sourceType, destType);
        return genericMethod?.Invoke(this, new[] { sourceValue });
    }

    private bool IsPrimitiveType(Type type)
    {
        return type.IsPrimitive ||
               type == typeof(string) ||
               type == typeof(decimal) ||
               type == typeof(DateTime) ||
               type == typeof(Guid) ||
               type.IsValueType;
    }
}