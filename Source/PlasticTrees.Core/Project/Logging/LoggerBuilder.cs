/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections.Generic;

namespace PlasticTrees.Logging {
  /// <summary>Creates loggers and configures their outputs.</summary>
  public sealed class LoggerBuilder {
    private readonly List<ILogOutput> _outputs = [];
    private bool _built;

    /// <summary>Sets the lowest severity that the logger will emit.</summary>
    public LogLevel MinimumLevel { get; set; } = LogLevel.Trace;

    /// <summary>Adds an output to the logger being built.</summary>
    /// <param name="output">The output to add.</param>
    /// <returns>This builder.</returns>
    public LoggerBuilder AddOutput(ILogOutput output) {
      if (_built) throw new InvalidOperationException("The logger has already been built.");
      if (output == null) throw new ArgumentNullException(nameof(output));
      _outputs.Add(output);
      return this;
    }

    /// <summary>Adds the standard console output.</summary>
    public LoggerBuilder AddConsole() { return AddOutput(new ConsoleLogOutput()); }
    /// <summary>Adds the debugger output.</summary>
    public LoggerBuilder AddDebug() { return AddOutput(new DebugLogOutput()); }
    /// <summary>Adds an output that appends events to a file.</summary>
    /// <param name="path">The path of the log file.</param>
    public LoggerBuilder AddFile(string path) { return AddOutput(new FileLogOutput(path)); }

    /// <summary>Builds a logger using the configured outputs.</summary>
    /// <returns>The configured logger.</returns>
    public ILogger Build() {
      if (_built) throw new InvalidOperationException("The logger has already been built.");
      if (_outputs.Count == 0) throw new InvalidOperationException("At least one log output must be configured.");
      _built = true;
      return new Logger(new List<ILogOutput>(_outputs), MinimumLevel);
    }
  }
}
