using Extension.Tool.Services;

namespace Extension.Tool.Test;
[TestFixture]
public class TransformerTest
{
    private ITransformer _transformer = null!;
    [Test]
    public void Transform_Expected()
    {
        _transformer = new TransfomerMapping();

        var personDto = new PersonDto()
        {
            Name = "Dillon",
            Age = 18,
            LastName = "Dhayanandan"
        };

        Person actual = _transformer.Transform<PersonDto, Person>(personDto);
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Name, Is.EqualTo("Dillon"));
        Assert.That(actual.Age, Is.EqualTo(18));
    }

}