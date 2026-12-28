/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace PlasticTrees.IO {
  /// <summary>
  ///   Represents a normalized file system path and provides utilities for
  ///   manipulating, inspecting, and comparing file system paths.
  /// </summary>
  /// <remarks>
  ///   All path separators are normalized to the platform-specific directory
  ///   separator when an instance is created.
  ///
  ///   Path comparisons are case-insensitive on Windows and case-sensitive
  ///   on other platforms. Equality compares normalized path strings without
  ///   resolving relative paths or canonicalizing path segments.
  /// </remarks>
  public sealed class FileSystemPath : IEquatable<FileSystemPath> {
#if PLATFORM_WIN32
    /// <summary>
    /// Gets the platform-specific directory separator character.
    /// </summary>
    [SuppressMessage("ReSharper", "InconsistentNaming")] public const char CORRECT_PATH_SEPARATOR = '\\';

    /// <summary>
    /// Gets the directory separator character that is not native to the platform.
    /// </summary>
    [SuppressMessage("ReSharper", "InconsistentNaming")] public const char INCORRECT_PATH_SEPARATOR = '/';
#else
  /// <summary>
  /// Gets the platform-specific directory separator character.
  /// </summary>
  [SuppressMessage("ReSharper", "InconsistentNaming")] public const char CORRECT_PATH_SEPARATOR = '/';

  /// <summary>
  /// Gets the directory separator character that is not native to the platform.
  /// </summary>
  [SuppressMessage("ReSharper", "InconsistentNaming")] public const char INCORRECT_PATH_SEPARATOR = '\\';
#endif

    /// <summary>
    /// Gets the normalized file system path represented by this instance.
    /// </summary>
    private readonly string _path;

    /// <summary>
    /// Initializes a new instance representing an empty path.
    /// </summary>
    public FileSystemPath()
      : this(string.Empty) {
    }

    /// <summary>
    ///   Initializes a new instance with the specified file system path.
    /// </summary>
    /// <param name="path">
    ///   The path to represent. Both directory separator characters are
    ///   normalized to the platform-specific directory separator.
    /// </param>
    /// <exception cref="ArgumentNullException">
    ///   Thrown when <paramref name="path"/> is <see langword="null"/>.
    /// </exception>
    public FileSystemPath(string path) {
      if (path == null)
        throw new ArgumentNullException(nameof(path));

      _path = NormalizeSeparators(path);
    }

    /// <summary>
    ///   Initializes a new instance by copying the path from another instance.
    /// </summary>
    /// <param name="path">The instance whose path will be copied.</param>
    /// <exception cref="ArgumentNullException">
    ///   Thrown when <paramref name="path"/> is <see langword="null"/>.
    /// </exception>
    public FileSystemPath(FileSystemPath? path) {
      if (path == null)
        throw new ArgumentNullException(nameof(path));

      _path = path._path;
    }

    /// <summary>
    ///   Gets the absolute path represented by this instance.
    /// </summary>
    /// <remarks>
    ///   Relative paths are resolved against the current working directory.
    /// </remarks>
    public string FullPath => Path.GetFullPath(_path);

    /// <summary>
    ///   Gets the final component of the path, excluding trailing directory separators.
    /// </summary>
    public string Name => Path.GetFileName(TrimEndingSeparators(_path));

    /// <summary>
    ///   Gets the extension of the final path component, including the leading period.
    /// </summary>
    public string Extension => Path.GetExtension(Name);

    /// <summary>
    ///   Gets the final path component without its extension.
    /// </summary>
    public string FileNameWithoutExtension =>
      Path.GetFileNameWithoutExtension(Name);

    /// <summary>
    ///   Gets the root component of the path.
    /// </summary>
    /// <remarks>
    ///   Returns an empty string when the path does not have a root.
    /// </remarks>
    public string Root => Path.GetPathRoot(_path) ?? string.Empty;

    /// <summary>
    ///   Gets a value indicating whether the path is rooted.
    /// </summary>
    public bool IsRooted => Path.IsPathRooted(_path);

    /// <summary>
    ///   Gets a value indicating whether the path is empty.
    /// </summary>
    public bool IsEmpty => string.IsNullOrEmpty(_path);

    /// <summary>
    ///   Gets the parent directory of the path.
    /// </summary>
    /// <remarks>
    ///   Trailing directory separators are removed before determining the parent.
    ///   Returns an empty path when the parent directory cannot be determined.
    /// </remarks>
    public FileSystemPath Parent {
      get {
        var trimmed = TrimEndingSeparators(_path);
        var parent = Path.GetDirectoryName(trimmed);

        return new FileSystemPath(parent ?? string.Empty);
      }
    }

    /// <summary>
    ///   Determines whether a file or directory exists at the specified path.
    /// </summary>
    /// <returns>
    ///   <see langword="true"/> if a file or directory exists; otherwise,
    ///   <see langword="false"/>.
    /// </returns>
    public bool Exists() {
      return File.Exists(_path) || Directory.Exists(_path);
    }

    /// <summary>
    ///   Determines whether a file exists at the specified path.
    /// </summary>
    /// <returns>
    ///   <see langword="true"/> if a file exists; otherwise, <see langword="false"/>.
    /// </returns>
    public bool IsFile() {
      return File.Exists(_path);
    }

    /// <summary>
    ///   Determines whether a directory exists at the specified path.
    /// </summary>
    /// <returns>
    ///   <see langword="true"/> if a directory exists; otherwise, <see langword="false"/>.
    /// </returns>
    public bool IsDirectory() {
      return Directory.Exists(_path);
    }

    /// <summary>
    ///   Determines whether a file exists at the specified path.
    /// </summary>
    /// <returns>
    ///   <see langword="true"/> if a file exists; otherwise, <see langword="false"/>.
    /// </returns>
    public bool FileExists() => File.Exists(_path);

    /// <summary>
    ///   Determines whether a directory exists at the specified path.
    /// </summary>
    /// <returns>
    ///   <see langword="true"/> if a directory exists; otherwise, <see langword="false"/>.
    /// </returns>
    public bool DirectoryExists() => Directory.Exists(_path);

    /// <summary>
    ///   Creates the directory represented by this path, including any
    ///   missing parent directories.
    /// </summary>
    /// <remarks>
    ///   If the directory already exists, this method does not create it again.
    /// </remarks>
    public void CreateDirectory() {
      Directory.CreateDirectory(_path);
    }

    /// <summary>
    ///   Creates the parent directory of the path, including any missing
    ///   parent directories.
    /// </summary>
    /// <remarks>
    ///   Does nothing when the path has no parent directory or its parent
    ///   cannot be determined.
    /// </remarks>
    public void CreateParentDirectory() {
      var parent = Path.GetDirectoryName(TrimEndingSeparators(_path));

      if (!string.IsNullOrEmpty(parent))
        Directory.CreateDirectory(parent);
    }

    /// <summary>
    ///   Combines this path with another path.
    /// </summary>
    /// <remarks>
    ///   The combination follows the behavior of <see cref="Path.Combine(string, string)"/>.
    ///   In particular, a rooted second path can replace the first path.
    /// </remarks>
    /// <param name="other">
    ///   The path to combine with this instance.
    /// </param>
    /// <returns>
    ///   A new instance containing the combined path.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///   Thrown when <paramref name="other"/> is <see langword="null"/>.
    /// </exception>
    public FileSystemPath Combine(FileSystemPath? other) {
      return other == null ? throw new ArgumentNullException(nameof(other)) : new FileSystemPath(Path.Combine(_path, other._path));
    }

    /// <summary>
    ///   Combines this path with another path represented as a string.
    /// </summary>
    /// <param name="other">
    ///   The path string to combine with this instance.
    /// </param>
    /// <returns>
    ///   A new instance containing the combined path.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///   Thrown when <paramref name="other"/> is <see langword="null"/>.
    /// </exception>
    public FileSystemPath Combine(string other) {
      return Combine(new FileSystemPath(other));
    }

    /// <summary>
    ///   Combines two file system paths using the division operator.
    /// </summary>
    /// <param name="left">
    ///   The base path.
    /// </param>
    /// <param name="right">
    ///   The path to append.
    /// </param>
    /// <returns>
    ///   A new instance containing the combined path.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///   Thrown when either operand is <see langword="null"/>.
    /// </exception>
    public static FileSystemPath operator /(FileSystemPath? left, FileSystemPath? right) {
      if (left == null)
        throw new ArgumentNullException(nameof(left));

      return left.Combine(right);
    }

    /// <summary>
    ///   Converts a string into a <see cref="FileSystemPath"/> instance.
    /// </summary>
    /// <param name="path">
    ///   The path string to convert.
    /// </param>
    /// <returns>
    ///   A new <see cref="FileSystemPath"/> instance, or <see langword="null"/>
    ///   when the input is <see langword="null"/>.
    /// </returns>
    public static implicit operator FileSystemPath(string path) {
      return new FileSystemPath(path);
    }

    /// <summary>
    ///   Converts a <see cref="FileSystemPath"/> instance into its normalized path string.
    /// </summary>
    ///   <param name="path">The path instance to convert.</param>
    /// <returns>
    ///   The normalized path string, or an empty string when the instance is
    ///   <see langword="null"/>.
    /// </returns>
    public static implicit operator string(FileSystemPath? path) {
      return path?._path ?? string.Empty;
    }

    /// <summary>
    ///   Determines whether the specified instance represents the same path
    ///   as this instance.
    /// </summary>
    /// <param name="other">
    ///   The instance to compare with.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> if both instances represent equivalent paths;
    ///   otherwise, <see langword="false"/>.
    /// </returns>
    /// <remarks>
    ///   Comparison is case-insensitive on Windows and case-sensitive on other
    ///   platforms. Directory separators are normalized before comparison.
    /// </remarks>
    public bool Equals(FileSystemPath? other) {
      return other is not null && string.Equals(NormalizeForComparison(_path), NormalizeForComparison(other._path));
    }

    /// <summary>
    ///   Determines whether the specified object represents the same path
    ///   as this instance.
    /// </summary>
    /// <param name="obj">
    ///   The object to compare with.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> if <paramref name="obj"/> is a
    ///   <see cref="FileSystemPath"/> representing an equivalent path;
    ///   otherwise, <see langword="false"/>.
    /// </returns>
    public override bool Equals(object? obj) {
      return obj is FileSystemPath other && Equals(other);
    }

    /// <summary>
    ///   Returns a hash code for the normalized path represented by this instance.
    /// </summary>
    /// <returns>
    ///   A hash code consistent with the path equality implementation.
    /// </returns>
    public override int GetHashCode() {
      return GetPathComparer().GetHashCode(NormalizeForComparison(_path));
    }

    /// <summary>
    ///   Determines whether two file system paths are equal.
    /// </summary>
    /// <param name="left">
    ///   The first path to compare.
    /// </param>
    /// <param name="right">
    ///   The second path to compare.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> if both operands represent equivalent paths;
    ///   otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator ==(FileSystemPath? left, FileSystemPath? right) {
      if (ReferenceEquals(left, right))
        return true;

      if (left is null || right is null)
        return false;

      return left.Equals(right);
    }

    /// <summary>
    ///   Determines whether two file system paths are not equal.
    /// </summary>
    /// <param name="left">
    ///   The first path to compare.
    /// </param>
    /// <param name="right">
    ///   The second path to compare.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> if the operands represent different paths;
    ///   otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator !=(FileSystemPath? left, FileSystemPath? right) {
      return !(left == right);
    }

    /// <summary>
    /// Returns the normalized path represented by this instance.
    /// </summary>
    /// <returns>The normalized path string.</returns>
    public override string ToString() {
      return _path;
    }

    /// <summary>
    ///   Normalizes all directory separator characters in the specified path
    ///   to the platform-specific directory separator.
    /// </summary>
    /// <param name="path">
    ///   The path whose separators should be normalized.
    /// </param>
    /// <returns>
    ///   The path with normalized directory separators.
    /// </returns>
    private static string NormalizeSeparators(string path) {
      return path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
    }

    /// <summary>
    ///   Normalizes a path for comparison by standardizing its directory separators.
    /// </summary>
    /// <param name="path">
    ///   The path to normalize.
    /// </param>
    /// <returns>
    ///   The normalized path string.
    /// </returns>
    private static string NormalizeForComparison(string path) {
      return NormalizeSeparators(path);
    }

    /// <summary>
    ///   Removes trailing directory separators from a path while preserving
    ///   its root separator.
    /// </summary>
    /// <param name="path">
    ///   The path to trim.
    /// </param>
    /// <returns>
    ///   The path without trailing directory separators, except when the
    ///   separators are part of its root.
    /// </returns>
    private static string TrimEndingSeparators(string path) {
      if (string.IsNullOrEmpty(path))
        return path;

      var root = Path.GetPathRoot(path) ?? string.Empty;
      var length = path.Length;

      while (length > root.Length && IsDirectorySeparator(path[length - 1])) {
        length--;
      }

      return length == path.Length
        ? path
        : path.Substring(0, length);
    }

    /// <summary>
    ///   Determines whether the specified character is a directory separator
    ///   recognized by the current platform.
    /// </summary>
    /// <param name="character">
    ///   The character to examine.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> if the character is a directory separator;
    ///   otherwise, <see langword="false"/>.
    /// </returns>
    private static bool IsDirectorySeparator(char character) {
      return character == Path.DirectorySeparatorChar || character == Path.AltDirectorySeparatorChar;
    }

    /// <summary>
    ///   Gets the string comparer appropriate for the current platform's
    ///   file system path comparison behavior.
    /// </summary>
    /// <returns>
    ///   <see cref="StringComparer.OrdinalIgnoreCase"/> on Windows;
    ///   otherwise, <see cref="StringComparer.Ordinal"/>.
    /// </returns>
    private static StringComparer GetPathComparer() {
      return Path.DirectorySeparatorChar == CORRECT_PATH_SEPARATOR
        ? StringComparer.OrdinalIgnoreCase
        : StringComparer.Ordinal;
    }
  }
}
