using System.Runtime.Serialization;

namespace Extension.Tool.Services;

/// <summary>
/// Represents an error that occurs during the object transformation process.
/// </summary>
[Serializable]
public class TransformationException : Exception
{
    public TransformationException() : base() { }

    public TransformationException(string message) : base(message) { }

    public TransformationException(string message, Exception innerException) 
        : base(message, innerException) { }

#pragma warning disable SYSLIB0051 // Included for cross-process/app-domain exception serialization compatibility
    protected TransformationException(SerializationInfo info, StreamingContext context)
        : base(info, context) { }
#pragma warning restore SYSLIB0051
}
