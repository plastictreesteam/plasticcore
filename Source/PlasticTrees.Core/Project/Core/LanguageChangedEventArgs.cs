/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees.Core {
  /// <summary>
  /// Event data from <seealso cref="ILocalize"/> for whether
  /// a new language has been loaded.
  /// </summary>
  public class LanguageChangedEventArgs : EventArgs {
    /// <summary>
    /// The newly loaded language.
    /// </summary>
    public Language NewLanguage { get; }

    /// <summary>
    /// The old language before the new one was loaded.
    /// </summary>
    public Language OldLanguage { get; }

    /// <summary>
    /// Initializes a new instance of the <seealso cref="LanguageChangedEventArgs"/> class.
    /// </summary>
    /// <param name="newLanguage">The value of the new language.</param>
    /// <param name="oldLanguage">The value of the old language.</param>
    public LanguageChangedEventArgs(Language newLanguage, Language oldLanguage) {
      NewLanguage = newLanguage;
      OldLanguage = oldLanguage;
    }
  }
}
