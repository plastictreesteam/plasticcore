using System;
using System.Runtime.Serialization;

namespace PlasticTrees.Core {
  /// <summary>
  /// Represents an error spewed within the Russet Music Player core.
  /// </summary>
  [Serializable]
  public class CoreException : Exception {
    public CoreException() {
    }

    public CoreException(string message) : base(message) {
    }

    public CoreException(string message, Exception innerException) : base(message, innerException) {
    }

    #if !NETSTANDARD1_3 || !NET40_OR_GREATER
    [Obsolete]
    #endif
    protected CoreException(SerializationInfo info, StreamingContext context) : base(info, context) {
    }
  }
}
