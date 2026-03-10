using System.Reflection;

namespace Extension.Tool.Services;

/// <summary>
/// Provides automatic property mapping between objects of different types using reflection.
/// Matches properties by name and type for safe, type-checked transformations.
/// </summary>
public class TransformerMapping : ITransformer
{
    /// <summary>
    /// Transforms a source object to a destination object of a different type by reflecting properties.
    /// Properties are matched by both name and type to ensure type safety.
    /// </summary>
    /// <typeparam name="TSource">The source object type</typeparam>
    /// <typeparam name="TDestination">The destination object type</typeparam>
    /// <param name="source">The source object to transform</param>
    /// <returns>A new destination object with mapped properties</returns>
    public TDestination Transform<TSource, TDestination>(TSource source)
        where TDestination : new()
    {
        ArgumentNullException.ThrowIfNull(source);

        TDestination destination = new TDestination();

        PropertyInfo[] sourceProps = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        PropertyInfo[] destProps = typeof(TDestination).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (PropertyInfo sourceProp in sourceProps)
        {
            PropertyInfo? destProp = destProps.FirstOrDefault(x => 
                x.Name == sourceProp.Name && x.PropertyType == sourceProp.PropertyType);

            if (destProp?.CanWrite == true)
            {
                object? value = sourceProp.GetValue(source);
                destProp.SetValue(destination, value);
            }
        }

        return destination;
    }
}

// Test DTOs - Source classes
public class SourcePerson { public string? Name { get; set; } public int Age { get; set; } }
public class SourcePersonWithGuid { public string? Name { get; set; } public Guid Id { get; set; } }
public class SourcePersonWithDate { public string? Name { get; set; } public DateTime CreatedAt { get; set; } }
public class SourcePersonWithSalary { public string? Name { get; set; } public decimal Salary { get; set; } }
public class SourceComplex { public string? FirstName { get; set; } public string? LastName { get; set; } public string? Email { get; set; } public bool IsActive { get; set; } }
public class SourcePersonReadOnly { public string? Name { get; set; } }
public class SourcePersonWithBool { public string? Name { get; set; } public bool IsVerified { get; set; } }

// Test DTOs - Destination classes
public class DestinationPerson { public string? Name { get; set; } public int Age { get; set; } }
public class DestinationPersonWithGuid { public string? Name { get; set; } public Guid Id { get; set; } }
public class DestinationPersonWithDate { public string? Name { get; set; } public DateTime CreatedAt { get; set; } }
public class DestinationPersonWithSalary { public string? Name { get; set; } public decimal Salary { get; set; } }
public class DestinationComplex { public string? FirstName { get; set; } public string? LastName { get; set; } public string? Email { get; set; } public bool IsActive { get; set; } }
public class PersonPartial { public string? Name { get; set; } public int Age { get; set; } }
public class PersonWithStringAge { public string? Name { get; set; } public string? Age { get; set; } }
public class PersonWithReadOnlyAge { public string? Name { get; set; } public int Age => 0; }
public class DestinationPersonWithBool { public string? Name { get; set; } public bool IsVerified { get; set; } }
public class EmptyClass { }