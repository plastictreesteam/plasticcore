/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees.Core {
  /// <summary>
  /// Represents an error within the localization
  /// utilities.
  /// </summary>

  [Serializable]
  public class LocalizationException : CoreException {
    public LocalizationException() { }
    public LocalizationException(string message) : base(message) { }
    public LocalizationException(string message, Exception inner) : base(message, inner) { }
#if !NETSTANDARD1_3 && !NET40_OR_GREATER
    [Obsolete]
#endif
    protected LocalizationException(
    System.Runtime.Serialization.SerializationInfo info,
    System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
  }
}
