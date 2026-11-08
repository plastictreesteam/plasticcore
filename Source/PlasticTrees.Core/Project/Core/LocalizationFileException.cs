/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees.Core {
  internal class LocalizationFileException : LocalizationException {
    public LocalizationFileException() { }
    public LocalizationFileException(string message) : base(message) { }
    public LocalizationFileException(string message, Exception inner) : base(message, inner) { }
#if !NETSTANDARD1_3 && !NET40_OR_GREATER
    [Obsolete]
#endif
    protected LocalizationFileException(
    System.Runtime.Serialization.SerializationInfo info,
    System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
  }
}
