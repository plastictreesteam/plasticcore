/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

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
