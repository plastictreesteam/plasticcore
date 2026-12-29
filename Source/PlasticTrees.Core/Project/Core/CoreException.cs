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
  ///   Represents an error thrown within the core.
  /// </summary>
  [Serializable]
  public class CoreException : Exception {
    /// <summary>
    ///   Creates a new empty instance of <see cref="CoreException"/>.
    /// </summary>
    public CoreException() {
    }

    /// <summary>
    ///   Creates a new instance of <see cref="CoreException"/> with an error message.
    /// </summary>
    /// <param name="message">
    ///   The error message that describes the cause of this exception.
    /// </param>
    public CoreException(string message) : base(message) {
    }

    /// <summary>
    ///   Creates a new instance of <see cref="CoreException"/> with an error message, and
    ///   inner <see cref="Exception"/>.
    /// </summary>
    /// <param name="message">
    ///   The error message that described the cause of this exception.
    /// </param>
    /// <param name="innerException">
    ///   The <see cref="Exception"/> that caused this exception.
    /// </param>
    public CoreException(string message, Exception innerException) : base(message, innerException) {
    }

    /// <summary>
    ///   Creates a new intance of <see cref="CoreException"/> with serialized data.
    /// </summary>
    /// <param name="info">
    ///   The <see cref="SerializationInfo"/> that holds the serialized object data about the
    ///   exception being thrown
    /// </param>
    /// <param name="context">
    ///   The <see cref="StreamingContext"/> that contains contextual information about the source
    ///   or destination.
    /// </param>
    #if !NETSTANDARD1_3 && !NET40_OR_GREATER
    [Obsolete]
    #endif
    protected CoreException(SerializationInfo info, StreamingContext context) : base(info, context) {
    }
  }
}
