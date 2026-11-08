/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

namespace PlasticTrees.Core {
  /// <summary>
  /// Extension methods for <seealso cref="ILocalize"/>.
  /// </summary>
  public static class ILocalizeEx {
    /// <summary>
    /// Formats a localization string.
    /// </summary>
    /// <param name="loc">The <seealso cref="ILocalize"/> instance.</param>
    /// <param name="key">The key of the localization item.</param>
    /// <param name="args">The <see langword="object"/> array to use for formatting.</param>
    /// <returns>
    /// The formatted version of the found localized string.
    /// </returns>
    public static string Format(this ILocalize loc, string key, params object[] args) {
      var localizedString = loc.Get(key);
      return string.IsNullOrEmpty(localizedString) ? key : string.Format(localizedString, args);
    }
  }
}
