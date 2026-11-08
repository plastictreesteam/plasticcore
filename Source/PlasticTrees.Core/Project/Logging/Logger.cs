/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace PlasticTrees.Logging {
  internal sealed class Logger : DisposableObject, ILogger {
    private readonly IList<ILogOutput> _outputs;
    private readonly LogLevel _minimumLevel;
    private readonly object _sync = new();

    public Logger(IList<ILogOutput> outputs, LogLevel minimumLevel) {
      _outputs = outputs;
      _minimumLevel = minimumLevel;
    }

    public void Log(LogLevel level, string message) {
      Write(level, message, null);
    }

    public void Log(LogLevel level, string format, params object?[]? args) {
      Write(level, Format(format, args), null);
    }

    public void Log(LogLevel level, Exception? ex) {
      Write(level, ex == null ? string.Empty : ex.Message, ex);
    }

    public void Log(LogLevel level, Exception? ex, string message) {
      Write(level, message, ex);
    }

    public void Log(LogLevel level, Exception? ex, string format, params object?[]? args) {
      Write(level, Format(format, args), ex);
    }

    private static string Format(string format, object?[]? args) {
      if (format == null) throw new ArgumentNullException(nameof(format));
      return string.Format(CultureInfo.InvariantCulture, format, args ?? []);
    }

    private void Write(LogLevel level, string message, Exception? exception) {
      lock (_sync) {
        ThrowIfDisposed();

        if (level < _minimumLevel)
          return;

        var caller = FindCaller();
        var sourceFileName = caller?.GetFileName();
        var sourceType = caller?.GetMethod()?.DeclaringType;
        var sourceTypeName = sourceType?.FullName;
        var logEvent = new LogEvent(DateTime.Now, level, message, exception, sourceFileName, sourceTypeName);

        foreach (var output in _outputs)
          output.Write(logEvent);
      }
    }

    private static StackFrame? FindCaller() {
      var trace = new StackTrace(true);
      for (var index = 0; index < trace.FrameCount; index++) {
        var frame = trace.GetFrame(index);
        var method = frame?.GetMethod();
        var declaringType = method == null ? null : method.DeclaringType;
        if (declaringType == null || declaringType == typeof(Logger) || declaringType == typeof(ILoggerEx))
          continue;

        return frame;
      }

      return null;
    }

    protected override void DisposeManagedResources() {
      lock (_sync) {
        foreach (var output in _outputs)
          output.Dispose();
      }
    }
  }
}
