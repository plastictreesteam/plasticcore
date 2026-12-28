/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Diagnostics.CodeAnalysis;

namespace PlasticTrees.Logging {
  /// <summary>
  ///   Writes log messages to one or more configured outputs.
  /// </summary>
  public interface ILogger {
    /// <summary>
    ///   Writes a message at the specified level.
    /// </summary>
    /// <param name="level">
    ///   The severity of the message.
    /// </param>
    /// <param name="message">
    ///   The message to write.
    /// </param>
    void Log(LogLevel level, string message);

    /// <summary>
    ///   Formats and writes a message at the specified level.
    /// </summary>
    /// <param name="level">
    ///   The severity of the message.
    /// </param>
    /// <param name="format">
    ///   A composite format string.
    /// </param>
    /// <param name="args">
    ///   The values used to format the message.
    /// </param>
    void Log(LogLevel level, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args);

    /// <summary>
    ///   Writes an exception at the specified level.
    /// </summary>
    /// <param name="level">The severity of the message.</param>
    /// <param name="ex">The exception to write.</param>
    void Log(LogLevel level, Exception? ex);

    /// <summary>Writes a message and exception at the specified level.</summary>
    /// <param name="level">The severity of the message.</param>
    /// <param name="ex">The associated exception.</param>
    /// <param name="message">The message to write.</param>
    void Log(LogLevel level, Exception? ex, string message);

    /// <summary>Formats and writes a message and exception at the specified level.</summary>
    /// <param name="level">The severity of the message.</param>
    /// <param name="ex">The associated exception.</param>
    /// <param name="format">A composite format string.</param>
    /// <param name="args">The values used to format the message.</param>
    void Log(LogLevel level, Exception? ex, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args);
  }
}
