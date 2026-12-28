/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PlasticTrees.Core;

namespace PlasticTrees.Json {
  /// <summary>
  ///   A <see cref="JsonConverter"/> that serializes any <see cref="Exception"/> to a JSON
  ///   object and back.
  /// </summary>
  /// <remarks>
  ///   <para>
  ///     The JSON looks like this (members without a value are omitted):
  ///     <c>{ "type", "message", "stackTrace", "source", "helpLink", "hResult", "data",
  ///     "innerException" | "innerExceptions" }</c>.
  ///   </para>
  ///   <para>
  ///     <b>Security:</b> the "type" member is never used to look up a type by name. When
  ///     reading, only exception types on an allow-list (see <see cref="AllowType(Type)"/>) are
  ///     recreated; everything else becomes a <see cref="SerializedException"/>. This avoids the
  ///     classic "attacker picks the type to instantiate" deserialization problem.
  ///   </para>
  ///   <para>
  ///     <b>Limitations:</b> type-specific properties (such as <c>ArgumentException.ParamName</c>)
  ///     are not transferred, although they're normally reflected in the message. Values in
  ///     <see cref="Exception.Data"/> come back as scalars (string, number, bool...); complex values
  ///     come back as their JSON text. Stack traces are restored on a best-effort basis.
  ///   </para>
  /// </remarks>
  public sealed class ExceptionConverter : JsonConverter {
    private const int DefaultMaxDepth = 16;

    private static readonly Type[] DefaultAllowedTypes = [
      typeof(ArgumentException),
      typeof(ArgumentNullException),
      typeof(ArgumentOutOfRangeException),
      typeof(InvalidOperationException),
      typeof(NotSupportedException),
      typeof(NotImplementedException),
      typeof(FormatException),
      typeof(InvalidCastException),
      typeof(OverflowException),
      typeof(ArithmeticException),
      typeof(NullReferenceException),
      typeof(IndexOutOfRangeException),
      typeof(UnauthorizedAccessException),
      typeof(TimeoutException),
      typeof(OperationCanceledException),
      typeof(KeyNotFoundException),
      typeof(IOException),
      typeof(FileNotFoundException),
      typeof(DirectoryNotFoundException),
      typeof(EndOfStreamException),
      typeof(InvalidDataException),
      typeof(AggregateException),

      // Russet exceptions
      typeof(CoreException),
      typeof(LocalizationException),
      typeof(LocalizationFileException),
      typeof(LocalizationStringNotFoundException),
    ];

    private static readonly FieldInfo? RemoteStackTraceField =
      typeof(Exception).GetField("_remoteStackTraceString", BindingFlags.Instance | BindingFlags.NonPublic);

    private static readonly PropertyInfo? HResultProperty =
      typeof(Exception).GetProperty("HResult", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    private readonly ConcurrentDictionary<string, Type> _allowed = new(StringComparer.Ordinal);

    /// <summary>
    /// Creates a converter that can recreate a default set of common .NET exception types.
    /// </summary>
    public ExceptionConverter()
      : this(DefaultAllowedTypes) {
    }

    /// <summary>
    /// Creates a converter that can recreate only the given exception types.
    /// </summary>
    public ExceptionConverter(IEnumerable<Type> allowedTypes) {
      if (allowedTypes == null)
        throw new ArgumentNullException(nameof(allowedTypes));

      foreach (var type in allowedTypes)
        AllowType(type);
    }

    /// <summary>
    /// Whether the stack trace is written. Turn this off if the receiver isn't trusted
    /// with file paths and code structure. Defaults to <see langword="true"/>.
    /// </summary>
    public bool IncludeStackTrace { get; set; } = true;

    /// <summary>
    /// How many levels of inner exceptions are written and read. Deeper ones are dropped.
    /// </summary>
    public int MaxDepth { get; set; } = DefaultMaxDepth;

    /// <summary>
    /// Allows <paramref name="type"/> to be recreated when read. It needs a public
    /// <c>(string)</c> or <c>(string, Exception)</c> constructor, otherwise it falls back
    /// to <see cref="SerializedException"/>. Configure before first use.
    /// </summary>
    public void AllowType(Type type) {
      if (type == null)
        throw new ArgumentNullException(nameof(type));

      if (!typeof(Exception).IsAssignableFrom(type) || type.IsAbstract)
        throw new ArgumentException(SR.TypeMustBeConcreteExceptionType, nameof(type));

      _allowed[type.FullName!] = type;
    }

    /// <inheritdoc cref="AllowType(Type)"/>
    public void AllowType<T>() where T : Exception {
      AllowType(typeof(T));
    }

    /// <inheritdoc/>
    public override bool CanConvert(Type objectType) {
      return typeof(Exception).IsAssignableFrom(objectType);
    }

    #region Writing

    /// <inheritdoc/>
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) {
      if (value is not Exception exception) {
        writer.WriteNull();
        return;
      }

      ToJson(exception, serializer, 0).WriteTo(writer);
    }

    private JObject ToJson(Exception exception, JsonSerializer serializer, int depth) {
      var json = new JObject {
        ["type"] = exception.GetType().FullName,
        ["message"] = exception.Message
      };

      if (IncludeStackTrace && exception.StackTrace != null)
        json["stackTrace"] = exception.StackTrace;

      if (exception.Source != null)
        json["source"] = exception.Source;

      if (exception.HelpLink != null)
        json["helpLink"] = exception.HelpLink;

      json["hResult"] = exception.HResult;

      if (exception.Data.Count > 0) {
        var data = new JObject();

        foreach (DictionaryEntry entry in exception.Data) {
          if (entry.Key == null)
            continue;

          try {
            data[entry.Key.ToString()!] = entry.Value == null
              ? JValue.CreateNull()
              : JToken.FromObject(entry.Value, serializer);
          } catch (JsonException) {
            // A value that can't be serialized is simply left out.
          }
        }

        if (data.HasValues)
          json["data"] = data;
      }

      if (depth >= MaxDepth) {
        return json;
      }

      if (exception is AggregateException aggregate) {
        var inner = new JArray();
        foreach (var child in aggregate.InnerExceptions)
          inner.Add(ToJson(child, serializer, depth + 1));

        if (inner.Count > 0)
          json["innerExceptions"] = inner;
      } else if (exception.InnerException != null) {
        json["innerException"] = ToJson(exception.InnerException, serializer, depth + 1);
      }

      return json;
    }

    #endregion

    #region Reading

    /// <inheritdoc/>
    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer) {
      if (reader.TokenType == JsonToken.Null)
        return null;

      if (reader.TokenType != JsonToken.StartObject)
        throw new JsonSerializationException("Expected a JSON object when reading an exception.");

      var json = JObject.Load(reader);
      var result = FromJson(json, 0);

      if (!objectType.IsInstanceOfType(result)) {
        throw new JsonSerializationException(
          "The exception '" + (GetString(json, "type") ?? "(unknown)") + "' can't be assigned to " + objectType + ".");
      }

      return result;
    }

    private Exception FromJson(JObject json, int depth) {
      var typeName = GetString(json, "type");
      var message = GetString(json, "message");
      var stackTrace = GetString(json, "stackTrace");

      Exception? inner = null;
      List<Exception>? inners = null;

      if (depth < MaxDepth) {
        if (json.GetValue("innerException", StringComparison.OrdinalIgnoreCase) is JObject innerJson)
          inner = FromJson(innerJson, depth + 1);

        if (json.GetValue("innerExceptions", StringComparison.OrdinalIgnoreCase) is JArray innerArray)
          inners = [.. innerArray.OfType<JObject>().Select(j => FromJson(j, depth + 1))];
      }

      Exception? exception = null;
      if (typeName != null && _allowed.TryGetValue(typeName, out var type)) {
        exception = TryCreate(type, message, inner, inners);

        if (exception != null && stackTrace != null)
          TrySetStackTrace(exception, stackTrace);
      }

      exception ??= new SerializedException(
        typeName, message, stackTrace, inner ?? inners?.FirstOrDefault());

      ApplyMetadata(exception, json);
      return exception;
    }

    private static Exception? TryCreate(Type type, string? message, Exception? inner, List<Exception>? inners) {
      if (type == typeof(AggregateException)) {
        return new AggregateException(
          message,
          inners ?? (inner != null ? [inner] : []));
      }

      try {
        var constructor = type.GetConstructor([typeof(string), typeof(Exception)]);
        if (constructor != null)
          return (Exception)constructor.Invoke([message, inner]);

        constructor = type.GetConstructor([typeof(string)]);
        if (constructor != null)
          return (Exception)constructor.Invoke([message]);
      } catch (TargetInvocationException) {
        // The constructor rejected the input; the caller falls back to SerializedException.
      }

      return null;
    }

    private static void ApplyMetadata(Exception exception, JObject json) {
      var source = GetString(json, "source");
      if (source != null)
        exception.Source = source;

      var helpLink = GetString(json, "helpLink");
      if (helpLink != null)
        exception.HelpLink = helpLink;

      var hresult = json.GetValue("hResult", StringComparison.OrdinalIgnoreCase);
      if (hresult is { Type: JTokenType.Integer }) {
        try {
          var value = (long)hresult;
          if (value is >= int.MinValue and <= int.MaxValue)
            TrySetHResult(exception, (int)value);
        } catch (OverflowException) {
          // Not a valid HRESULT; ignore.
        }
      }

      if (json.GetValue("data", StringComparison.OrdinalIgnoreCase) is not JObject data) {
        return;
      }

      {
        foreach (var property in data.Properties()) {
          var value = property.Value is JValue scalar ? scalar.Value : property.Value.ToString(Formatting.None);

          try {
            exception.Data[property.Name] = value;
          } catch (ArgumentException) {
            // Exception.Data only accepts serializable values; keep the text instead.
            exception.Data[property.Name] = Convert.ToString(value, CultureInfo.InvariantCulture);
          }
        }
      }
    }

    private static string? GetString(JObject json, string name) {
      var token = json.GetValue(name, StringComparison.OrdinalIgnoreCase);
      return token is { Type: JTokenType.String } ? (string?)token : null;
    }

    private static void TrySetStackTrace(Exception exception, string stackTrace) {
      if (RemoteStackTraceField == null)
        return;

      try {
        RemoteStackTraceField.SetValue(exception, stackTrace);
      } catch (Exception ex) when (ex is MemberAccessException or ArgumentException) {
      }
    }

    private static void TrySetHResult(Exception exception, int hresult) {
      if (HResultProperty == null)
        return;

      try {
        HResultProperty.SetValue(exception, hresult, null);
      } catch (Exception ex) when (
        ex is MemberAccessException or ArgumentException or TargetException or TargetInvocationException) {
      }
    }

    #endregion
  }
}
