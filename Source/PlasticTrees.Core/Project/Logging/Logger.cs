/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace PlasticTrees.Logging {
  internal sealed class Logger : ILogger, IDisposable {
    private readonly IList<ILogOutput> _outputs;
    private readonly IList<Type> _excludedTypes;
    private readonly LogLevel _minimumLevel;
    private readonly object _sync = new();

    /// <summary>
    ///   Determines whether this object has been disposed or not.
    /// </summary>
    public bool IsDisposed { get; private set; }
    
    public Logger(IList<ILogOutput> outputs, IList<Type> excludedTypes, LogLevel minimumLevel) {
      _outputs = outputs;
      _excludedTypes = excludedTypes;
      _minimumLevel = minimumLevel;
    }

    public void Log(LogLevel level, string message) {
      Write(level, message, null);
    }

    public void Log(LogLevel level, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
      Write(level, Format(format, args), null);
    }

    public void Log(LogLevel level, Exception? ex) {
      Write(level, ex == null ? string.Empty : ex.Message, ex);
    }

    public void Log(LogLevel level, Exception? ex, string message) {
      Write(level, message, ex);
    }

    public void Log(LogLevel level, Exception? ex, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object?[]? args) {
      Write(level, Format(format, args), ex);
    }

    private static string Format(string format, object?[]? args) {
      return format == null ? throw new ArgumentNullException(nameof(format)) : string.Format(CultureInfo.InvariantCulture, format, args ?? []);
    }

    private void Write(LogLevel level, string message, Exception? exception) {
      if (IsDisposed)
        throw new ObjectDisposedException(nameof(Logger));
      
      lock (_sync) {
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

    private StackFrame? FindCaller() {
      var trace = new StackTrace(true);
      for (var index = 0; index < trace.FrameCount; index++) {
        var frame = trace.GetFrame(index);
        var method = frame?.GetMethod();
        var declaringType = method?.DeclaringType;
        if (declaringType == null || _excludedTypes.All(type => declaringType.FullName == type.FullName))
          continue;

        return frame;
      }

      return null;
    }

    public void Dispose() {
      if (IsDisposed)
        return;
      
      lock (_sync) {
        foreach (var output in _outputs)
          output.Dispose();
      }

      IsDisposed = true;
    }
  }
}
