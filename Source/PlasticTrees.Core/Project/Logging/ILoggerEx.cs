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
  ///   Extension methods for <seealso cref="ILogger"/>.
  /// </summary>
  // ReSharper disable once InconsistentNaming
  public static class ILoggerEx {
    #region Trace
    extension(ILogger logger)
    {
      /// <summary>Writes a message at the <seealso cref="LogLevel.Trace"/> level.</summary>
      /// <param name="message">The message to write.</param>
      public void Trace(string message) {
        logger.Log(LogLevel.Trace, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Trace"/> level.</summary>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Trace([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Trace, format, args);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Trace"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      public void Trace(Exception? exception) {
        logger.Log(LogLevel.Trace, exception);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Trace"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="message">The message to write.</param>
      public void Trace(Exception? exception, string message) {
        logger.Log(LogLevel.Trace, exception, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Trace"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Trace(Exception? exception, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Trace, exception, format, args);
      }
    }

    #endregion // Trace

    #region Debug
    extension(ILogger logger)
    {
      /// <summary>Writes a message at the <seealso cref="LogLevel.Debug"/> level.</summary>
      /// <param name="message">The message to write.</param>
      public void Debug(string message) {
        logger.Log(LogLevel.Debug, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Debug"/> level.</summary>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Debug([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Debug, format, args);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Debug"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      public void Debug(Exception? exception) {
        logger.Log(LogLevel.Debug, exception);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Debug"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="message">The message to write.</param>
      public void Debug(Exception? exception, string message) {
        logger.Log(LogLevel.Debug, exception, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Debug"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Debug(Exception? exception, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Debug, exception, format, args);
      }
    }

    #endregion // Debug

    #region Info
    extension(ILogger logger)
    {
      /// <summary>Writes a message at the <seealso cref="LogLevel.Info"/> level.</summary>
      /// <param name="message">The message to write.</param>
      public void Info(string message) {
        logger.Log(LogLevel.Info, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Info"/> level.</summary>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Info([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Info, format, args);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Info"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      public void Info(Exception? exception) {
        logger.Log(LogLevel.Info, exception);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Info"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="message">The message to write.</param>
      public void Info(Exception? exception, string message) {
        logger.Log(LogLevel.Info, exception, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Info"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Info(Exception? exception, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Info, exception, format, args);
      }
    }

    #endregion // Info

    #region Warning
    extension(ILogger logger)
    {
      /// <summary>Writes a message at the <seealso cref="LogLevel.Warning"/> level.</summary>
      /// <param name="message">The message to write.</param>
      public void Warning(string message) {
        logger.Log(LogLevel.Warning, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Warning"/> level.</summary>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Warning([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Warning, format, args);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Warning"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      public void Warning(Exception? exception) {
        logger.Log(LogLevel.Warning, exception);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Warning"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="message">The message to write.</param>
      public void Warning(Exception? exception, string message) {
        logger.Log(LogLevel.Warning, exception, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Warning"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Warning(Exception? exception, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Warning, exception, format, args);
      }
    }

    #endregion // Warning

    #region Error
    extension(ILogger logger)
    {
      /// <summary>Writes a message at the <seealso cref="LogLevel.Error"/> level.</summary>
      /// <param name="message">The message to write.</param>
      public void Error(string message) {
        logger.Log(LogLevel.Error, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Error"/> level.</summary>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Error([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Error, format, args);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Error"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      public void Error(Exception? exception) {
        logger.Log(LogLevel.Error, exception);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Error"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="message">The message to write.</param>
      public void Error(Exception? exception, string message) {
        logger.Log(LogLevel.Error, exception, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Error"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Error(Exception? exception, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Error, exception, format, args);
      }
    }

    #endregion // Error

    #region Critical
    extension(ILogger logger)
    {
      /// <summary>Writes a message at the <seealso cref="LogLevel.Critical"/> level.</summary>
      /// <param name="message">The message to write.</param>
      public void Critical(string message) {
        logger.Log(LogLevel.Critical, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Critical"/> level.</summary>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Critical([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Critical, format, args);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Critical"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      public void Critical(Exception? exception) {
        logger.Log(LogLevel.Critical, exception);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Critical"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="message">The message to write.</param>
      public void Critical(Exception? exception, string message) {
        logger.Log(LogLevel.Critical, exception, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Critical"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Critical(Exception? exception, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Critical, exception, format, args);
      }
    }

    #endregion // Critical

    #region Fatal
    extension(ILogger logger)
    {
      /// <summary>Writes a message at the <seealso cref="LogLevel.Fatal"/> level.</summary>
      /// <param name="message">The message to write.</param>
      public void Fatal(string message) {
        logger.Log(LogLevel.Fatal, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Fatal"/> level.</summary>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Fatal([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Fatal, format, args);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Fatal"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      public void Fatal(Exception? exception) {
        logger.Log(LogLevel.Fatal, exception);
      }

      /// <summary>Writes a message at the <seealso cref="LogLevel.Fatal"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="message">The message to write.</param>
      public void Fatal(Exception? exception, string message) {
        logger.Log(LogLevel.Fatal, exception, message);
      }

      /// <summary>Formats and writes a message at the <seealso cref="LogLevel.Fatal"/> level.</summary>
      /// <param name="exception">The associated exception.</param>
      /// <param name="format">A composite format string.</param>
      /// <param name="args">The values used to format the message.</param>
      public void Fatal(Exception? exception, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
        logger.Log(LogLevel.Fatal, exception, format, args);
      }
    }

    #endregion // Fatal
  }
}
