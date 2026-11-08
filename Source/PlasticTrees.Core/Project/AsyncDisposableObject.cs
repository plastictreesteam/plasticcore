/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Threading.Tasks;

namespace PlasticTrees {
  /// <summary>
  /// 
  /// </summary>
  public abstract class AsyncDisposableObject : IAsyncDisposable, IDisposable, IDisposableObservable {
    /// <summary>
    /// Determines whether this object has been disposed or not.
    /// </summary>
    public bool IsDisposed { get; private set; } = false;

    /// <summary>
    /// 
    /// </summary>
    ~AsyncDisposableObject() {
#pragma warning disable VSTHRD002 // Avoid problematic synchronous waits
      DisposeAsync(false).GetAwaiter().GetResult();
#pragma warning restore VSTHRD002 // Avoid problematic synchronous waits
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
    protected virtual Task DisposeManagedResourcesAsync() {
      return Task.CompletedTask;
    }

    /// <summary>
    /// Disposes unmanaged (unsafe, raw) objects.
    /// </summary>
    protected virtual unsafe Task DisposeUnmanagedResourcesAsync() {
      return Task.CompletedTask;
    }

    /// <summary>
    /// Releases and disposes managed and unmanaged resources from this object.
    /// </summary>
    /// <param name="disposing">Whether to dispose both managed and unmanaged or just the unmanaged objects only.</param>
    protected virtual async ValueTask DisposeAsync(bool disposing) {
      if (IsDisposed) return;

      if (disposing) {
        await DisposeManagedResourcesAsync();
      }

      await DisposeUnmanagedResourcesAsync();

      IsDisposed = true;
    }

    /// <summary>
    /// Releases and disposes managed and unmanaged resources from this object.
    /// </summary>
    public async ValueTask DisposeAsync() {
      await DisposeAsync(true);
      GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases and disposes managed and unmanaged resources from this object.
    /// </summary>
    public void Dispose() {
#pragma warning disable VSTHRD002 // Avoid problematic synchronous waits
      DisposeAsync().GetAwaiter().GetResult();
#pragma warning restore VSTHRD002 // Avoid problematic synchronous waits
      GC.SuppressFinalize(this);
    }
  }
}
