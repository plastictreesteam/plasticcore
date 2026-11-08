/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees {
  /// <summary>
  /// 
  /// </summary>
  public abstract class DisposableObject : IDisposable, IDisposableObservable {
    /// <summary>
    /// Determines whether this object has been disposed or not.
    /// </summary>
    public bool IsDisposed { get; private set; } = false;

    /// <summary>
    /// 
    /// </summary>
    ~DisposableObject() {
      Dispose(false);
    }

    /// <summary>
    /// Throws a <seealso cref="ObjectDisposedException"/> if
    /// this object has already been disposed.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if this object has already been disposed.</exception>
    public void ThrowIfDisposed() {
      if (!IsDisposed)
        return;

      throw new ObjectDisposedException(nameof(DisposableObject), "This object has already been disposed.");
    }

    /// <summary>
    /// Disposes managed .NET objects.
    /// </summary>
    protected virtual void DisposeManagedResources() {
    }

    /// <summary>
    /// Disposes unmanaged (unsafe, raw) objects.
    /// </summary>
    protected virtual unsafe void DisposeUnmanagedResources() {
    }

    /// <summary>
    /// Releases and disposes managed and unmanaged resources from this object.
    /// </summary>
    /// <param name="disposing">Whether to dispose both managed and unmanaged or just the unmanaged objects only.</param>
    protected virtual void Dispose(bool disposing) {
      if (IsDisposed) return;

      if (disposing) {
        DisposeManagedResources();
      }

      DisposeUnmanagedResources();

      IsDisposed = true;
    }

    /// <summary>
    /// Releases and disposes managed and unmanaged resources from this object.
    /// </summary>
    public void Dispose() {
      Dispose(true);
      GC.SuppressFinalize(this);
    }
  }
}
