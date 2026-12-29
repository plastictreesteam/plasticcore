#if !NET5_0_OR_GREATER
#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace System {
#pragma warning restore IDE0130 // Namespace does not match folder structure
  using System.Diagnostics.CodeAnalysis;

  internal static class TypePolyfills {
    /// <summary>
    ///   Determines whether the current type can be assigned to a variable of the specified
    ///   <paramref name="targetType"/>.
    /// </summary>
    /// <param name="type">
    ///   The current type.
    /// </param>
    /// <param name="targetType">
    ///   The type to compare with the current type.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> if any of the following conditions is true:
    ///   <list type="bullet">
    ///     <item>
    ///       <para>
    ///         The current instance and <paramref name="targetType"/> represent the same type.
    ///       </para>
    ///     </item>
    ///     <item>
    ///       <para>
    ///         The current type is derived either directly or indirectly from <paramref name="targetType"/>.
    ///         The current type is derived directly from <paramref name="targetType"/> if it inherits from
    ///         <paramref name="targetType"/>; the current type is derived indirectly from <paramref name="targetType"/>
    ///         if it inherits from a succession of one or more classes that inherit from <paramref name="targetType"/>.
    ///       </para>
    ///     </item>
    ///     <item>
    ///       <para>
    ///         <paramref name="targetType"/> is an interface that the current type implements.
    ///       </para>
    ///     </item>
    ///     <item>
    ///       <para>
    ///         The current type is a generic type parameter, and <paramref name="targetType"/> represents one of the
    ///         constraints of the current type.
    ///       </para>
    ///     </item>
    ///     <item>
    ///       <para>
    ///         The current type represents a value type, and <paramref name="targetType"/> represents <see cref="Nullable{T}"/>
    ///         (<c>Nullable(Of T)</c> in Visual Basic).
    ///       </para>
    ///     </item>
    ///   </list>
    ///   <see langword="false"/> if none of these conditions are true, or if <paramref name="targetType"/> is <see langword="null"/>.
    /// </returns>
    public static bool IsAssignableTo(this Type type, [NotNullWhen(true)] Type? targetType) {
      if (type is null)
        throw new ArgumentNullException(nameof(type));

      return targetType?.IsAssignableFrom(type) ?? false;
    }
  }
}
#endif // !NET5_0_OR_GREATER

#if !NET8_0_OR_GREATER
#pragma warning disable IDE0130 // Namespace does not match folder structure
  namespace System.Diagnostics.CodeAnalysis {
#pragma warning restore IDE0130 // Namespace does not match folder structure
  /// <summary>Specifies the syntax used in a string.</summary>
  [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
  internal sealed class StringSyntaxAttribute : Attribute {
    /// <summary>Initializes the <see cref="StringSyntaxAttribute"/> with the identifier of the syntax used.</summary>
    /// <param name="syntax">The syntax identifier.</param>
    public StringSyntaxAttribute(string syntax) {
      Syntax = syntax;
      Arguments = new object[] { };
    }

    /// <summary>Initializes the <see cref="StringSyntaxAttribute"/> with the identifier of the syntax used.</summary>
    /// <param name="syntax">The syntax identifier.</param>
    /// <param name="arguments">Optional arguments associated with the specific syntax employed.</param>
    public StringSyntaxAttribute(string syntax, params object[] arguments) {
      Syntax = syntax;
      Arguments = arguments;
    }

    /// <summary>Gets the identifier of the syntax used.</summary>
    public string Syntax { get; }

    /// <summary>Optional arguments associated with the specific syntax employed.</summary>
    public object[] Arguments { get; }

    /// <summary>The syntax identifier for strings containing composite formats for string formatting.</summary>
    public const string CompositeFormat = nameof(CompositeFormat);

    /// <summary>The syntax identifier for strings containing date format specifiers.</summary>
    public const string DateOnlyFormat = nameof(DateOnlyFormat);

    /// <summary>The syntax identifier for strings containing date and time format specifiers.</summary>
    public const string DateTimeFormat = nameof(DateTimeFormat);

    /// <summary>The syntax identifier for strings containing <see cref="Enum"/> format specifiers.</summary>
    public const string EnumFormat = nameof(EnumFormat);

    /// <summary>The syntax identifier for strings containing <see cref="Guid"/> format specifiers.</summary>
    public const string GuidFormat = nameof(GuidFormat);

    /// <summary>The syntax identifier for strings containing JavaScript Object Notation (JSON).</summary>
    public const string Json = nameof(Json);

    /// <summary>The syntax identifier for strings containing numeric format specifiers.</summary>
    public const string NumericFormat = nameof(NumericFormat);

    /// <summary>The syntax identifier for strings containing regular expressions.</summary>
    public const string Regex = nameof(Regex);

    /// <summary>The syntax identifier for strings containing time format specifiers.</summary>
    public const string TimeOnlyFormat = nameof(TimeOnlyFormat);

    /// <summary>The syntax identifier for strings containing <see cref="TimeSpan"/> format specifiers.</summary>
    public const string TimeSpanFormat = nameof(TimeSpanFormat);

    /// <summary>The syntax identifier for strings containing URIs.</summary>
    public const string Uri = nameof(Uri);

    /// <summary>The syntax identifier for strings containing XML.</summary>
    public const string Xml = nameof(Xml);
  }
}
#endif

#if !NETCOREAPP2_0_OR_GREATER
#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace System.Collections.Generic {
#pragma warning restore IDE0130 // Namespace does not match folder structure
  /// <summary>Provides downlevel polyfills for dictionary instance methods.</summary>
  internal static class DictionaryPolyfills {
    public static bool TryAdd<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value) {
      if (dictionary is null) {
        throw new ArgumentNullException(nameof(dictionary));
      }

      if (!dictionary.ContainsKey(key)) {
        dictionary.Add(key, value);
        return true;
      }

      return false;
    }

    extension<TKey, TValue>(Dictionary<TKey, TValue> dictionary) where TKey : notnull {
      public bool Remove(TKey key, out TValue? value) {
        if (!dictionary.TryGetValue(key, out value)) {
          return false;
        }

        return dictionary.Remove(key);
      }
    }
  }
}
#endif
