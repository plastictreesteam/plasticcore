using System;

namespace PlasticTrees.Logging {
  /// <summary>Receives log events from a <see cref="Logger"/>.</summary>
  public interface ILogOutput : IDisposable {
    /// <summary>Writes a log event to this output.</summary>
    /// <param name="logEvent">The event to write.</param>
    void Write(LogEvent logEvent);
  }
}
