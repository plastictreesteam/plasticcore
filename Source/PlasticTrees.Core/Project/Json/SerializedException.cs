/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees.Json {
  /// <summary>
  /// Stands in for an exception that was serialized by <see cref="ExceptionConverter"/>
  /// but whose original type can't (or may not) be recreated on this side.
  /// It carries the original type name and stack trace as plain data.
  /// </summary>
  public sealed class SerializedException : Exception {
    /// <summary>
    /// The full name of the original exception's type, or <see langword="null"/> if unknown.
    /// </summary>
    public string? OriginalTypeName { get; }

    /// <summary>
    /// The stack trace of the original exception, or <see langword="null"/> if it
    /// wasn't thrown or the sender chose not to include it.
    /// </summary>
    public string? RemoteStackTrace { get; }

    /// <inheritdoc />
    public SerializedException(string? originalTypeName, string? message, string? remoteStackTrace, Exception? innerException)
      : base(message, innerException) {
      OriginalTypeName = originalTypeName;
      RemoteStackTrace = remoteStackTrace;
    }

    /// <inheritdoc/>
    public override string? StackTrace => RemoteStackTrace ?? base.StackTrace;

    /// <inheritdoc/>
    public override string ToString() {
      var text = (OriginalTypeName ?? nameof(SerializedException)) + ": " + Message;

      if (InnerException != null) {
        text += " ---> " + InnerException + Environment.NewLine +
                "   --- End of inner exception stack trace ---";
      }

      if (StackTrace != null)
        text += Environment.NewLine + StackTrace;

      return text;
    }
  }

}
