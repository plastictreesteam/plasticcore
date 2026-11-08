/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees {
  /// <summary>
  /// 
  /// </summary>
  public class ConfigurationChangedEventArgs : EventArgs {
    /// <summary>
    /// The key name of the property.
    /// </summary>
    public string Key { get; }
    
    /// <summary>
    /// The value of the property.
    /// </summary>
    public object? Value { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public ConfigurationChangedEventArgs(string key, object? value) {
      Key = key ?? throw new ArgumentNullException(nameof(key));
      Value = value;
    }
  }
}
