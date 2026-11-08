/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Runtime.Serialization;

namespace PlasticTrees.Core {
  /// <summary>
  /// Represents an error spewed within the core.
  /// </summary>
  [Serializable]
  public class CoreException : Exception {
    public CoreException() {
    }

    public CoreException(string message) : base(message) {
    }

    public CoreException(string message, Exception innerException) : base(message, innerException) {
    }

    #if !NETSTANDARD1_3 && !NET40_OR_GREATER
    [Obsolete]
    #endif
    protected CoreException(SerializationInfo info, StreamingContext context) : base(info, context) {
    }
  }
}
