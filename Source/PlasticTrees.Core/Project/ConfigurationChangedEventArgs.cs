/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

using PlasticTrees.Configuration;

namespace PlasticTrees {
  /// <summary>
  ///   Event data for the <see cref="ConfigurationManager.ConfigurationChanged"/> event.
  /// </summary>
  /// <param name="key">
  ///   THe key name of the changed property.
  /// </param>
  /// <param name="value">
  ///   The value of the changed propertey
  /// </param>
  /// <exception cref="ArgumentNullException">
  ///   Thrown if <paramref name="key"/> is passed as <see langword="null"/>.
  /// </exception>
  public class ConfigurationChangedEventArgs(string key, object? value) : EventArgs {
    /// <summary>
    ///   The key name of the changed property.
    /// </summary>
    public string Key { get; } = key ?? throw new ArgumentNullException(nameof(key));

    /// <summary>
    ///   The value of the changed property.
    /// </summary>
    public object? Value { get; } = value;
  }
}
