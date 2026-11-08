namespace PlasticTrees.Logging {
  /// <summary>Convenience factory for creating logger builders.</summary>
  public static class LoggerFactory {
    /// <summary>Creates an empty logger builder.</summary>
    public static LoggerBuilder CreateBuilder() { return new LoggerBuilder(); }
  }
}
