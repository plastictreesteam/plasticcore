/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees.Logging {
  /// <summary>
  ///   Receives log events from a <see cref="Logger"/>.
  /// </summary>
  public interface ILogOutput : IDisposable {
    /// <summary>
    ///   Writes a log event to this output.
    /// </summary>
    /// <param name="logEvent">
    ///   The event to write.
    /// </param>
    void Write(LogEvent logEvent);
  }
}
