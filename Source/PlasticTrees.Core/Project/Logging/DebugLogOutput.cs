/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Diagnostics;

namespace PlasticTrees.Logging {

  /// <summary>Writes events to the system debugger.</summary>
  public sealed class DebugLogOutput : ILogOutput {
    /// <inheritdoc />
    public void Write(LogEvent logEvent) {
      if (logEvent == null) throw new ArgumentNullException(nameof(logEvent));
      Trace.WriteLine(logEvent.ToString());
    }

    /// <inheritdoc />
    public void Dispose() {
      GC.SuppressFinalize(this);
    }
  }
}
