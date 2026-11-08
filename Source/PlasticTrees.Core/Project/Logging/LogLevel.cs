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
