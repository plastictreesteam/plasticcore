using System;

namespace PlasticTrees.Core {

  [Serializable]
  public class LocalizationStringNotFoundException : LocalizationException {
    public LocalizationStringNotFoundException() { }
    public LocalizationStringNotFoundException(string message) : base(message) { }
    public LocalizationStringNotFoundException(string message, Exception inner) : base(message, inner) { }
#if !NETSTANDARD1_3 || !NET40_OR_GREATER
    [Obsolete]
#endif
    protected LocalizationStringNotFoundException(
    System.Runtime.Serialization.SerializationInfo info,
    System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
  }
}
