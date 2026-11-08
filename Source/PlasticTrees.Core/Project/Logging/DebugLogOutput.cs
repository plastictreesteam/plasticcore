using System;

namespace PlasticTrees.Logging {

  /// <summary>Writes events to the system debugger.</summary>
  public sealed class DebugLogOutput : ILogOutput {
    /// <inheritdoc />
    public void Write(LogEvent logEvent) {
      if (logEvent == null) throw new ArgumentNullException(nameof(logEvent));
      System.Diagnostics.Debug.WriteLine(logEvent.ToString());
    }
    /// <inheritdoc />
    public void Dispose() {
      GC.SuppressFinalize(this);
    }
  }
}
