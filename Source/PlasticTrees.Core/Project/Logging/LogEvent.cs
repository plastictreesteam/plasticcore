/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Globalization;
using System.IO;

namespace PlasticTrees.Logging {
  /// <summary>A single structured log event.</summary>
  public sealed class LogEvent {
    /// <summary>Creates a log event.</summary>
    public LogEvent(DateTime timestamp, LogLevel level, string message, Exception? exception = null, string? sourceFileName = null, string? sourceTypeName = null) {
      Timestamp = timestamp;
      Level = level;
      Message = message ?? string.Empty;
      Exception = exception;
      SourceFileName = sourceFileName;
      SourceTypeName = sourceTypeName;
    }

    /// <summary>The local time at which the event was created.</summary>
    public DateTime Timestamp { get; }
    /// <summary>The event severity.</summary>
    public LogLevel Level { get; }
    /// <summary>The rendered event message.</summary>
    public string Message { get; }
    /// <summary>The exception associated with the event, if any.</summary>
    public Exception? Exception { get; }
    /// <summary>The source file name, when debug symbols are available.</summary>
    public string? SourceFileName { get; }
    /// <summary>The fully qualified type name that issued the event, when available.</summary>
    public string? SourceTypeName { get; }

    /// <summary>Returns a readable representation of this event.</summary>
    public override string ToString() {
      var source = string.IsNullOrEmpty(SourceTypeName) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " [{0}{1}]", SourceTypeName, string.IsNullOrEmpty(SourceFileName) ? string.Empty : " (" + Path.GetFileName(SourceFileName) + ")");
      var result = string.Format(CultureInfo.InvariantCulture, "{0:yyyy-MM-dd HH:mm:ss.fff} [{1,-8}]{2} {3}", Timestamp, Level, source, Message);
      return Exception == null ? result : result + Environment.NewLine + Exception;
    }
  }
}
