/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections.Generic;
using System.IO;

namespace PlasticTrees.Logging {
  /// <summary>Writes events to the process console.</summary>
  public sealed class ConsoleLogOutput : ILogOutput {
    private static readonly Dictionary<LogLevel, ConsoleColor> Colors = new() {
      { LogLevel.Trace,     ConsoleColor.Gray },
      { LogLevel.Debug,     ConsoleColor.Blue },
      { LogLevel.Info,      ConsoleColor.Green },
      { LogLevel.Warning,   ConsoleColor.Yellow },
      { LogLevel.Error,     ConsoleColor.Red },
      { LogLevel.Critical,  ConsoleColor.White },
      { LogLevel.Fatal,     ConsoleColor.DarkRed },
    };

    /// <inheritdoc />
    public void Write(LogEvent logEvent) {
      if (logEvent == null) throw new ArgumentNullException(nameof(logEvent));

      Console.ForegroundColor = ConsoleColor.DarkGray;
      Console.Write(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
      Console.ResetColor();

      Console.Write(' ');
      Console.Write('[');

      Console.ForegroundColor = Colors[logEvent.Level];
      Console.Write("{0, -8}", logEvent.Level.ToString());
      Console.ResetColor();

      Console.Write(']');
      Console.Write(' ');
      Console.Write('[');

      Console.ForegroundColor = ConsoleColor.Magenta;
      Console.Write(logEvent.SourceTypeName);
      Console.ResetColor();

      Console.Write(' ');
      Console.Write('(');

      var fileName = !string.IsNullOrEmpty(Path.GetFileName(logEvent.SourceFileName)) ? Path.GetFileName(logEvent.SourceFileName) : logEvent.SourceFileName;

      Console.ForegroundColor = ConsoleColor.DarkMagenta;
      Console.Write(fileName);
      Console.ResetColor();
      Console.Write(')');
      Console.Write(']');
      Console.Write(' ');

      Console.ForegroundColor = Colors[logEvent.Level];
      Console.WriteLine(logEvent.Message);
      Console.ResetColor();
    }

    /// <inheritdoc />
    public void Dispose() {
      GC.SuppressFinalize(this);
    }
  }
}
