/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;

using Newtonsoft.Json;

namespace PlasticTrees.Logging {
  /// <summary>
  ///   A single structured log event.
  /// </summary>
  [Serializable]
  [DataContract]
  [JsonObject]
  public sealed class LogEvent(DateTime timestamp, LogLevel level, string message, Exception? exception = null, string? sourceFileName = null, string? sourceTypeName = null) {
    /// <summary>
    ///   The local time at which the event was created.
    /// </summary>
    [DataMember]
    [JsonProperty]
    public DateTime Timestamp { get; } = timestamp;

    /// <summary>
    ///   The event severity.
    /// </summary>
    [DataMember]
    [JsonProperty]
    public LogLevel Level { get; } = level;

    /// <summary>
    ///   The rendered event message.
    /// </summary>
    [DataMember]
    [JsonProperty]
    public string Message { get; } = message ?? string.Empty;

    /// <summary>
    ///   The exception associated with the event, if any.
    /// </summary>
    [IgnoreDataMember]
    [JsonIgnore]
    public Exception? Exception { get; } = exception;

    /// <summary>
    ///   The source file name, when debug symbols are available.
    /// </summary>
    [DataMember]
    [JsonProperty]
    public string? SourceFileName { get; } = sourceFileName;

    /// <summary>
    ///   The fully qualified type name that issued the event, when available.
    /// </summary>
    [DataMember]
    [JsonProperty]
    public string? SourceTypeName { get; } = sourceTypeName;

    /// <summary>
    ///   Returns a readable representation of this event.
    /// </summary>
    public override string ToString() {
      var source = string.IsNullOrEmpty(SourceTypeName) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " [{0}{1}]", SourceTypeName, string.IsNullOrEmpty(SourceFileName) ? string.Empty : " (" + Path.GetFileName(SourceFileName) + ")");
      var result = string.Format(CultureInfo.InvariantCulture, "{0:yyyy-MM-dd HH:mm:ss.fff} [{1,-8}]{2} {3}", Timestamp, Level, source, Message);
      return Exception == null ? result : result + Environment.NewLine + Exception;
    }
  }
}
