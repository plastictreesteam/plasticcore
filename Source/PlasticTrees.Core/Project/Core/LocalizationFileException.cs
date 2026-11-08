using System;

namespace PlasticTrees.Core {
  internal class LocalizationFileException : LocalizationException {
    public LocalizationFileException() { }
    public LocalizationFileException(string message) : base(message) { }
    public LocalizationFileException(string message, Exception inner) : base(message, inner) { }
#if !NETSTANDARD1_3 || !NET40_OR_GREATER
    [Obsolete]
#endif
    protected LocalizationFileException(
    System.Runtime.Serialization.SerializationInfo info,
    System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
  }
}
