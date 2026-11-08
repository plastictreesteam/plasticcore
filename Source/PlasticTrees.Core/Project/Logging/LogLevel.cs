/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

namespace PlasticTrees.Logging {
  /// <summary>
  /// The logging levels.
  /// </summary>
  public enum LogLevel {
    /// <summary>
    /// The most verbose level, shown in DEBUG builds.
    /// </summary>
    Trace = -2,

    /// <summary>
    /// The debug level, shown in certain parts of the logger.
    /// </summary>
    Debug = -1,

    /// <summary>
    /// The informative level.
    /// </summary>
    Info = 0,

    /// <summary>
    /// The warning level.
    /// </summary>
    Warning,

    /// <summary>
    /// The error level.
    /// </summary>
    Error,

    /// <summary>
    /// The critical level.
    /// </summary>
    Critical,

    /// <summary>
    /// The fatal level.
    /// </summary>
    Fatal
  }
}
