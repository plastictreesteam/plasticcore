using System;

namespace PlasticTrees.Core {
  /// <summary>
  /// Represents an error within the localization
  /// utilities of Russet Music Player.
  /// </summary>

  [Serializable]
  public class LocalizationException : CoreException {
    public LocalizationException() { }
    public LocalizationException(string message) : base(message) { }
    public LocalizationException(string message, Exception inner) : base(message, inner) { }
#if !NETSTANDARD1_3 || !NET40_OR_GREATER
    [Obsolete]
#endif
    protected LocalizationException(
    System.Runtime.Serialization.SerializationInfo info,
    System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
  }
}
