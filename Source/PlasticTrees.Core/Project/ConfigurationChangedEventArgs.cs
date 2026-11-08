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
    public object Value { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public ConfigurationChangedEventArgs(string key, object value) {
      Key = key ?? throw new ArgumentNullException(nameof(key));
      Value = value;
    }
  }
}
