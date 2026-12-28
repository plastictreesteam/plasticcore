/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PlasticTrees.IO;

namespace PlasticTrees.Core {
  /// <summary>
  ///   The dynamic localization manager.
  /// </summary>
  public sealed class Localize : ILocalize {
    private const string LanguageKey = "language";
    private const string LocaleKey = "locale";

    private sealed class Snapshot {
      public Language Language { get; }
      public string? Locale { get; }
      public Dictionary<string, string?> Strings { get; }

      public Snapshot(Language language, string? locale, Dictionary<string, string?> strings) {
        Language = language;
        Locale = locale;
        Strings = strings;
      }
    }

    private volatile Snapshot _current =
      new(Language.English, null, [with(StringComparer.Ordinal)]);

    /// <summary>
    ///   Invoked when a new language has been loaded.
    /// </summary>
    public event LanguageChangedEventHandler? LanguageChanged;

    /// <summary>
    ///   The language of the currently loaded localization file.
    /// </summary>
    public Language CurrentLanguage => _current.Language;

    /// <summary>
    ///   The locale code (like <c>en-US</c>) of the currently loaded file,
    ///   or <see langword="null"/> if the file doesn't specify one.
    /// </summary>
    public string? CurrentLocale => _current?.Locale;

    /// <summary>
    ///   Loads a localization file like <c>russet_english.json</c>.
    /// </summary>
    /// <param name="path">
    ///   The path to the localization file.
    /// </param>
    public void LoadFile(FileSystemPath path) {
      JObject root;

      try {
        root = JObject.Parse(File.ReadAllText(path, Encoding.UTF8));
      } catch (JsonReaderException ex) {
        throw new LocalizationFileException(
          $"'{path}' is not valid JSON: {ex.Message}", ex);
      }

      var language = ReadLanguage(root, path);
      var locale = ReadLocale(root);

      var strings = new Dictionary<string, string?>(StringComparer.Ordinal);
      Flatten(root, null, strings, isRoot: true);

      var oldLanguage = _current?.Language ?? Language.English;
      _current = new Snapshot(language, locale, strings);
      LanguageChanged?.Invoke(this, new LanguageChangedEventArgs(language, oldLanguage));
    }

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
    public string? Get(string key) {
      return TryGet(key, out var result) ? result : throw new LocalizationStringNotFoundException(PrivateErrorHelpers.Format(SR.LocaleStringMissing, key));
    }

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
    public bool TryGet(string key, out string? result) {
      if (key != null && _current.Strings.TryGetValue(key, out result))
        return true;
      result = null;
      return false;
    }

    private static Language ReadLanguage(JObject root, string? filePath) {
      var token = root[LanguageKey];

      if (token is not { Type: JTokenType.String })
        throw new LocalizationFileException(
          $"'{filePath}' is missing the required string property '{LanguageKey}'.");

      var text = ((string?)token)?.Trim();

      if (!Enum.TryParse(text, ignoreCase: true, result: out Language language)
          || !Enum.IsDefined(typeof(Language), language)) {
        throw new LocalizationFileException(
          $"'{filePath}' has an unsupported language '{text}'. Supported: " +
          string.Join(", ", Enum.GetNames(typeof(Language))) + ".");
      }

      return language;
    }
    private static string? ReadLocale(JObject root) {
      var token = root[LocaleKey];
      if (token == null || token.Type != JTokenType.String)
        return null;

      var locale = ((string?)token)?.Trim();
      return locale?.Length == 0 ? null : locale;
    }
    private static void Flatten(JObject obj, string? prefix,
                                Dictionary<string, string?> output, bool isRoot = false) {
      foreach (var prop in obj.Properties()) {
        if (isRoot && prop.Name is LanguageKey or LocaleKey)
          continue;

        var key = prefix == null ? prop.Name : prefix + "." + prop.Name;

        if (prop.Value is JObject child)
          Flatten(child, key, output);
        else if (prop.Value.Type == JTokenType.String)
          output[key] = (string?)prop.Value;
      }
    }
  }
}
