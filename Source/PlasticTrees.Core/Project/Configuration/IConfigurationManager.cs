/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using PlasticTrees.IO;

namespace PlasticTrees.Configuration {
  /// <summary>
  ///   Manages Russet's currently loaded configuration.
  /// </summary>
  public interface IConfigurationManager {
    /// <summary>
    ///   Invoked whenever any property/configuration item has been changed.
    /// </summary>
    event EventHandler<ConfigurationChangedEventArgs>? ConfigurationChanged;

    /// <summary>
    ///   Loads a configuration file specified in <paramref name="configurationFile"/>.
    ///   It MUST be a valid JSON file.
    /// </summary>
    /// <param name="configurationFile">
    ///   The path to the configuration file.
    /// </param>
    void Load(FileSystemPath configurationFile);

    /// <summary>
    ///   Sets the configuration values to their respective defaults.
    /// </summary>
    void UseDefaults();
    
    /// <summary>
    ///   Tries to get a configuration value from its <paramref name="key"/>.
    /// </summary>
    /// <param name="key">
    ///   The key name of the configuration item.
    /// </param>
    /// <returns>
    ///   The value of the configuration item if it's found, otherwise <see langword="null"/>.
    ///   Though it's important to note that the value itself can also be <see langword="null"/>,
    ///   if it was specified to be <see langword="null"/> or an empty string.
    /// </returns>
    object? Get(string key);
    
    /// <summary>
    ///   Tries to get a configuration value from its <paramref name="key"/>.
    /// </summary>
    /// <typeparam name="T">
    ///   The type of the value.
    /// </typeparam>
    /// <param name="key">
    ///   The key name of the configuration item.
    /// </param>
    /// <returns>
    ///   The value of the configuration item if it's found (as a <typeparamref name="T"/>),
    ///   otherwise <see langword="null"/>. Though it's important to note that the value itself
    ///   can also be <see langword="null"/>, if it was specified to be <see langword="null"/>
    ///   or an empty string.
    /// </returns>
    T? Get<T>(string key);
    
    /// <summary>
    ///   Sets the value of a configuration item that's been referred to
    ///   it's <paramref name="key"/> name.
    /// </summary>
    /// <param name="key">
    ///   The key name of the configuration item.
    /// </param>
    /// <param name="value">
    ///   The new value to set to that configuration item.
    /// </param>
    void Set(string key, object? value);
    
    /// <summary>
    ///   Removes a configuration item by its <paramref name="key"/>.
    /// </summary>
    /// <param name="key">
    ///   The key name of the configuration item.
    /// </param>
    void Remove(string key);

    /// <summary>
    ///   Saves the new configuration to the last file loaded earlier.
    /// </summary>
    void Save();
    
    /// <summary>
    ///   Gets or sets the value of a configuration item that's been
    ///   referred to it's <paramref name="key"/> name.
    /// </summary>
    /// <param name="key">The key name of the configuration item.</param>
    /// <returns>
    ///   The value of the configuration item if it's found, otherwise <see langword="null"/>.
    ///   Though it's important to note that the value itself can also be <see langword="null"/>,
    ///   if it was specified to be <see langword="null"/> or an empty string.
    /// </returns>
    object? this[string key] { get; set; }
  }
}
