using System;

namespace PlasticTrees {
  /// <summary>
  /// An observable <seealso cref="IDisposable"/>.
  /// </summary>
  public interface IDisposableObservable {
    /// <summary>
    /// Determines whether this object has been disposed or not.
    /// </summary>
    bool IsDisposed { get; }
  }
}
