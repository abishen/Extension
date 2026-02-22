using Extension.Tool.Services;
using NUnit.Framework;
using System;

namespace Extension.Tool.Test;

public class TransformationExceptionTests
{
    private class ThrowingDestination
    {
        public string? Name
        {
            get => null;
            set => throw new InvalidOperationException("Cannot set Name");
        }
        public int Age { get; set; }
    }

    [Test]
    public void Constructor_NoParameters_CreatesException()
    {
        // Act
        var exception = new TransformationException();

        // Assert
        Assert.That(exception, Is.Not.Null);
        Assert.That(exception, Is.TypeOf<TransformationException>());
    }

    [Test]
    public void Constructor_WithMessage_SetsMessage()
    {
        // Arrange
        var message = "Transformation failed";

        // Act
        var exception = new TransformationException(message);

        // Assert
        Assert.That(exception.Message, Is.EqualTo(message));
    }

    [Test]
    public void Constructor_WithMessageAndInnerException_SetsBothProperties()
    {
        // Arrange
        var message = "Transformation failed";
        var innerException = new InvalidOperationException("Inner error");

        // Act
        var exception = new TransformationException(message, innerException);

        // Assert
        Assert.That(exception.Message, Is.EqualTo(message));
        Assert.That(exception.InnerException, Is.EqualTo(innerException));
    }

    [Test]
    public void TransformationException_InheritsFromException()
    {
        // Arrange & Act
        var exception = new TransformationException("Test");

        // Assert
        Assert.That(exception, Is.AssignableTo<Exception>());
    }

    [Test]
    public void Transform_WhenPropertySetterThrows_ThrowsTransformationExceptionWithInnerException()
    {
        // Arrange
        var config = new TransformerConfig();
        var transformer = new Transfomer(config);
        var source = new PersonDto { Name = "Test", Age = 25 };

        // Act & Assert
        var ex = Assert.Throws<TransformationException>(
            () => transformer.Transform<PersonDto, ThrowingDestination>(source));
        Assert.That(ex!.InnerException, Is.Not.Null);
    }
}
