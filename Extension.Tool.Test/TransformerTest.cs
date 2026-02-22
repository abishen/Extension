using Extension.Tool.Services;

namespace Extension.Tool.Test;

[TestFixture]
public class TransformerTest
{
    private ITransformer _transformer = null!;
    private TransformerConfig _config = null!;

    [SetUp]
    public void Setup()
    {
        _config = new TransformerConfig();
        _transformer = new Transfomer(_config);
    }

    [Test]
    public void Transform_SimpleProperties_MapsSuccessfully()
    {
        var source = new PersonDto { Name = "John", Age = 30, LastName = "Doe" };
        
        var result = _transformer.Transform<PersonDto, Person>(source);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("John"));
        Assert.That(result.Age, Is.EqualTo(30));
        Assert.That(result.LastName, Is.EqualTo("Doe"));
    }

    [Test]
    public void Transform_WithNullProperties_MapsNullValues()
    {
        var source = new PersonDto { Name = "Jane", Age = 25, LastName = null };
        
        var result = _transformer.Transform<PersonDto, Person>(source);

        Assert.That(result.Name, Is.EqualTo("Jane"));
        Assert.That(result.LastName, Is.Null);
    }

    [Test]
    public void Transform_NestedObjects_MapsRecursively()
    {
        var source = new PersonDtoWithAddress
        {
            Name = "Bob",
            Age = 40,
            Address = new AddressDto { Street = "123 Main St", City = "Springfield" }
        };

        var result = _transformer.Transform<PersonDtoWithAddress, PersonWithAddress>(source);

        Assert.That(result.Name, Is.EqualTo("Bob"));
        Assert.That(result.Address, Is.Not.Null);
        Assert.That(result.Address.Street, Is.EqualTo("123 Main St"));
        Assert.That(result.Address.City, Is.EqualTo("Springfield"));
    }

    [Test]
    public void Transform_NestedObjectNull_MapsNullNested()
    {
        var source = new PersonDtoWithAddress { Name = "Alice", Age = 35, Address = null };

        var result = _transformer.Transform<PersonDtoWithAddress, PersonWithAddress>(source);

        Assert.That(result.Name, Is.EqualTo("Alice"));
        Assert.That(result.Address, Is.Null);
    }

    [Test]
    public void Transform_MissingDestinationProperty_SkipsMapping()
    {
        var source = new PersonDto { Name = "Eve", Age = 32, LastName = "Brown" };
        
        var result = _transformer.Transform<PersonDto, PersonPartial>(source);

        Assert.That(result.Name, Is.EqualTo("Eve"));
        Assert.That(result.Age, Is.EqualTo(32));
    }

    [Test]
    public void Transform_ReadOnlyProperty_SkipsMapping()
    {
        var source = new PersonDto { Name = "Chris", Age = 26, LastName = "Green" };
        
        var result = _transformer.Transform<PersonDto, PersonWithReadOnly>(source);

        Assert.That(result.Name, Is.EqualTo("Chris"));
    }

    [Test]
    public void Transform_DifferentTypeProperties_SkipsIncompatibleTypes()
    {
        var source = new PersonDto { Name = "Dana", Age = 29, LastName = "White" };
        
        var result = _transformer.Transform<PersonDto, PersonWithDifferentTypes>(source);

        Assert.That(result.Name, Is.EqualTo("Dana"));
    }

    [Test] 
    public void Transform_GuidProperty_MapsSuccessfully()
    {
        var guid = Guid.NewGuid();
        var source = new PersonDtoWithGuid { Name = "Frank", Id = guid };
        
        var result = _transformer.Transform<PersonDtoWithGuid, PersonWithGuid>(source);

        Assert.That(result.Id, Is.EqualTo(guid));
    }

    [Test]
    public void Transform_DateTimeProperty_MapsSuccessfully()
    {
        var date = new DateTime(2024, 1, 15);
        var source = new PersonDtoWithDate { Name = "Grace", CreatedAt = date };
        
        var result = _transformer.Transform<PersonDtoWithDate, PersonWithDate>(source);

        Assert.That(result.CreatedAt, Is.EqualTo(date));
    }

    [Test]
    public void Transform_DecimalProperty_MapsSuccessfully()
    {
        var source = new PersonDtoWithSalary { Name = "Henry", Salary = 75000.50m };
        
        var result = _transformer.Transform<PersonDtoWithSalary, PersonWithSalary>(source);

        Assert.That(result.Salary, Is.EqualTo(75000.50m));
    }

    [Test]
    public void Transform_NoMatchingProperties_CreatesEmptyDestination()
    {
        var source = new PersonDto { Name = "Ivy", Age = 27, LastName = "Black" };
        
        var result = _transformer.Transform<PersonDto, EmptyClass>(source);

        Assert.That(result, Is.Not.Null);
    }
}

// Test DTOs and Models
public class AddressDto { public string Street { get; set; } = string.Empty; public string City { get; set; } = string.Empty; }
public class Address { public string Street { get; set; } = string.Empty; public string City { get; set; } = string.Empty; }
public class PersonDtoWithAddress { public string Name { get; set; } = string.Empty; public int Age { get; set; } public AddressDto? Address { get; set; } }
public class PersonWithAddress { public string Name { get; set; } = string.Empty; public int Age { get; set; } public Address? Address { get; set; } }
public class CustomPerson { public string FullName { get; set; } = string.Empty; public int Years { get; set; } }
public class PersonPartial { public string Name { get; set; } = string.Empty; public int Age { get; set; } }
public class PersonWithReadOnly { public string Name { get; set; } = string.Empty; public int Age => 0; }
public class PersonWithDifferentTypes { public string Name { get; set; } = string.Empty; public string Age { get; set; } = string.Empty; }
public class PersonDtoWithGuid { public string Name { get; set; } = string.Empty; public Guid Id { get; set; } }
public class PersonWithGuid { public string Name { get; set; } = string.Empty; public Guid Id { get; set; } }
public class PersonDtoWithDate { public string Name { get; set; } = string.Empty; public DateTime CreatedAt { get; set; } }
public class PersonWithDate { public string Name { get; set; } = string.Empty; public DateTime CreatedAt { get; set; } }
public class PersonDtoWithSalary { public string Name { get; set; } = string.Empty; public decimal Salary { get; set; } }
public class PersonWithSalary { public string Name { get; set; } = string.Empty; public decimal Salary { get; set; } }
public class EmptyClass { }