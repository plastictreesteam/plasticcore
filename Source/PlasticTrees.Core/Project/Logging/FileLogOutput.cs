/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.IO;

namespace PlasticTrees.Logging {
  /// <summary>
  ///   Appends events to a text file.
  /// </summary>
  public sealed class FileLogOutput : ILogOutput {
    private readonly StreamWriter _writer;
    private readonly object _sync = new();

    /// <summary>
    ///   Opens a file for appending log events, creating its directory if needed.
    /// </summary>
    /// <param name="path">
    ///   The path of the log file.
    /// </param>
    public FileLogOutput(string path) {
      if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path));
      var directory = Path.GetDirectoryName(Path.GetFullPath(path));
      #if !NETSTANDARD1_3 || !NET40_OR_GREATER
      if (string.IsNullOrEmpty(directory)) throw new NullReferenceException(nameof(directory));
      #endif
      if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
      _writer = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read)) { AutoFlush = true };
    }

    /// <inheritdoc />
    public void Write(LogEvent logEvent) {
      if (logEvent == null) throw new ArgumentNullException(nameof(logEvent));
      lock (_sync) _writer.WriteLine(logEvent.ToString());
    }

    /// <inheritdoc />
    public void Dispose() {
      lock (_sync)
        _writer.Dispose();
    }
  }
}
