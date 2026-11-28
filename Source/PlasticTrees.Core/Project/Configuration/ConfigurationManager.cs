using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PlasticTrees.IO;

namespace PlasticTrees.Configuration {
  /// <inheritdoc cref="IConfigurationManager"/>
  public class ConfigurationManager : IConfigurationManager, IDisposable, INotifyPropertyChanging, INotifyPropertyChanged {
    /// <inheritdoc/>
    public event PropertyChangingEventHandler? PropertyChanging;
    
    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;
    
    /// <inheritdoc/>
    public event EventHandler<ConfigurationChangedEventArgs>? ConfigurationChanged;
    
    /// <summary>
    /// Determines whether this object has been disposed or not.
    /// </summary>
    public bool IsDisposed { get; private set; }
    
    private readonly object _lock = new();
    private readonly bool _saveOnDispose;
    
    private JObject _root = new();
    private FileSystemPath? _path;

    /// <summary>
    /// Creates a new <seealso cref="ConfigurationManager"/> object.
    /// </summary>
    /// <param name="saveOnDispose">
    /// Whether to save the configuration to a file upon calling
    /// the <seealso cref="ConfigurationManager.Dispose"/> function.
    /// </param>
    public ConfigurationManager(bool saveOnDispose = false) {
      _saveOnDispose = saveOnDispose;
    }
 
    /// <inheritdoc/>
    public void Load(FileSystemPath configurationFile) {
      if (configurationFile == null)
        throw new ArgumentNullException(nameof(configurationFile));
      if (!configurationFile.FileExists())
        throw new FileNotFoundException(configurationFile.ToString());
      
      _path = configurationFile;
      var json = File.ReadAllText(configurationFile);

      var settings = new JsonLoadSettings {
        CommentHandling = CommentHandling.Load,
        DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
      };
      var parsed = JObject.Parse(json, settings);
 
      lock (_lock) {
        _root = parsed;
      }
    }

    /// <inheritdoc/>
    public virtual void UseDefaults() {
    }
 
    /// <inheritdoc/>
    public object? Get(string key) {
      if (key == null) throw new ArgumentNullException(nameof(key));
 
      lock (_lock) {
        return _root.TryGetValue(key, StringComparison.Ordinal, out var token)
          ? ToNative(token)
          : null;
      }
    }

    /// <inheritdoc/>
    public T? Get<T>(string key) {
      return (T?)Get(key);
    }
 
    /// <inheritdoc/>
    public void Set(string key, object? value) {
      if (key == null) throw new ArgumentNullException(nameof(key));

      var oldValue = Get(key);
      if (value?.Equals(oldValue) == true)
        return;
 
      var token = value == null ? JValue.CreateNull() : JToken.FromObject(value);
 
      PropertyChanging?.Invoke(this, new PropertyChangingEventArgs("Item[]"));
      lock (_lock) {
        _root[key] = token;
      }
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
      ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs(key, value));
    }
 
    /// <inheritdoc/>
    public void Remove(string key) {
      if (key == null) throw new ArgumentNullException(nameof(key));
 
      lock (_lock) {
        _root.Remove(key);
      }
    }

    /// <inheritdoc/>
    public void Save() {
      var serializer = JsonSerializer.CreateDefault();
      serializer.NullValueHandling = NullValueHandling.Include;
      serializer.Formatting = Formatting.Indented;
      serializer.MissingMemberHandling = MissingMemberHandling.Ignore;

      using Stream stream = File.OpenWrite(_path);
      using var streamWriter = new StreamWriter(stream);
      serializer.Serialize(streamWriter, _root);
    }
 
    /// <inheritdoc/>
    public object? this[string key] {
      get => Get(key);
      set => Set(key, value);
    }

    /// <inheritdoc/>
    public void Dispose() {
      if (IsDisposed)
        return;
      
      if (_saveOnDispose)
        Save();

      IsDisposed = true;
    }

    /// <summary>
    /// Converts a <see cref="JToken"/> into plain .NET objects:
    /// primitives for values, <see cref="Dictionary{TKey,TValue}"/> for objects
    /// and <see cref="List{T}"/> for arrays.
    /// </summary>
    private static object? ToNative(JToken token) {
      switch (token) {
        case JValue value:
          return value.Value; // null for JSON null
        case JObject obj: {
          var dict = new Dictionary<string, object?>();
          foreach (var prop in obj.Properties()) {
            dict[prop.Name] = ToNative(prop.Value);
          }
          return dict;
        }
        case JArray array: {
          return array.Select(ToNative).ToList();
        }
        default:
          return token.ToString();
      }
    }
  }
}
