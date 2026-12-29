/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Runtime.Serialization;

namespace PlasticTrees.Core {
  /// <summary>
  ///   A <see cref="LocalizationException"/> about a missing localization string.
  /// </summary>
  [Serializable]
  public class LocalizationStringNotFoundException : LocalizationException {
    /// <inheritdoc />
    public LocalizationStringNotFoundException() { }
    /// <inheritdoc />
    public LocalizationStringNotFoundException(string message) : base(message) { }
    /// <inheritdoc />
    public LocalizationStringNotFoundException(string message, Exception inner) : base(message, inner) { }
    /// <inheritdoc />
#if !NETSTANDARD1_3 && !NET40_OR_GREATER
    [Obsolete]
#endif
    protected LocalizationStringNotFoundException(
    SerializationInfo info,
    StreamingContext context) : base(info, context) { }
  }
}
