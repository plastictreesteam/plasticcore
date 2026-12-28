/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

namespace PlasticTrees.Logging {
  /// <summary>
  ///   Convenience factory for creating logger builders.
  /// </summary>
  public static class LoggerFactory {
    /// <summary>
    ///   Creates an empty logger builder.
    /// </summary>
    public static LoggerBuilder CreateBuilder() { return new LoggerBuilder(); }
  }
}
