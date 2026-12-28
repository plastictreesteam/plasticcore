/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using PlasticTrees.IO;

namespace PlasticTrees.Core {
  /// <summary>
  ///   The dynamic localization manager.
  /// </summary>
  public interface ILocalize {
    /// <summary>
    ///   Invoked when a new language has been loaded.
    /// </summary>
    event LanguageChangedEventHandler? LanguageChanged;

    /// <summary>
    ///   The language of the currently loaded localization file.
    /// </summary>
    Language CurrentLanguage { get; }

    /// <summary>
    ///   The locale code (like <c>en-US</c>) of the currently loaded file,
    ///   or <see langword="null"/> if the file doesn't specify one.
    /// </summary>
    string? CurrentLocale { get; }

    /// <summary>
    ///   Loads a localization file like <c>russet_english.json</c>.
    /// </summary>
    /// <param name="path">
    ///   The path to the localization file.
    /// </param>
    void LoadFile(FileSystemPath path);

    /// <summary>
    ///   Gets a localized string from a key.
    /// </summary>
    /// <param name="key">
    ///   The key of the localization item.
    /// </param>
    /// <returns>
    ///   The localized string that matches the item's key.
    /// </returns>
    /// <exception cref="LocalizationStringNotFoundException">
    ///   Thrown if the localized string is not found.
    /// </exception>
    string? Get(string key);

    /// <summary>
    ///   Tries to get a localized string from a key.
    /// </summary>
    /// <param name="key">
    ///   The key of the localization item.
    /// </param>
    /// <param name="result">
    ///   The output string that returns the localized string that matches the item's key,
    ///   otherwise <see langword="null"/> if it's not found.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> on success, <see langword="false"/> if not.
    ///   If it's successful, then it will return the found localized item's value in to
    ///   <paramref name="result"/>, otherwise <see langword="null"/>.
    /// </returns>
    bool TryGet(string key, out string? result);
  }
}
