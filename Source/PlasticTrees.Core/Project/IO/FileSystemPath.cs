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
  public sealed class FileSystemPath : IEquatable<FileSystemPath> {
    #if PLATFORM_WIN32
    [SuppressMessage("ReSharper", "InconsistentNaming")] public const char CORRECT_PATH_SEPARATOR = '\\';
    [SuppressMessage("ReSharper", "InconsistentNaming")] public const char INCORRECT_PATH_SEPARATOR = '/';
    #else
    [SuppressMessage("ReSharper", "InconsistentNaming")] public const char CORRECT_PATH_SEPARATOR = '/';
    [SuppressMessage("ReSharper", "InconsistentNaming")] public const char INCORRECT_PATH_SEPARATOR = '\\';
    #endif

    private readonly string _path;

    public FileSystemPath()
      : this(string.Empty) {
    }

    public FileSystemPath(string? path) {
      if (path == null)
        throw new ArgumentNullException(nameof(path));

      _path = NormalizeSeparators(path);
    }

    public FileSystemPath(FileSystemPath? path) {
      if (path == null)
        throw new ArgumentNullException(nameof(path));

      _path = path._path;
    }

    public string FullPath => Path.GetFullPath(_path);

    public string Name => Path.GetFileName(TrimEndingSeparators(_path));

    public string Extension => Path.GetExtension(Name);

    public string FileNameWithoutExtension =>
      Path.GetFileNameWithoutExtension(Name);

    public string Root => Path.GetPathRoot(_path) ?? string.Empty;

    public bool IsRooted => Path.IsPathRooted(_path);

    public bool IsEmpty => string.IsNullOrEmpty(_path);

    public FileSystemPath Parent {
      get {
        var trimmed = TrimEndingSeparators(_path);
        var parent = Path.GetDirectoryName(trimmed);

        return new FileSystemPath(parent ?? string.Empty);
      }
    }

    public bool Exists() {
      return File.Exists(_path) || Directory.Exists(_path);
    }

    public bool IsFile() {
      return File.Exists(_path);
    }

    public bool IsDirectory() {
      return Directory.Exists(_path);
    }

    public bool FileExists() => File.Exists(_path);

    public bool DirectoryExists() => Directory.Exists(_path);

    public void CreateDirectory() {
      Directory.CreateDirectory(_path);
    }

    public void CreateParentDirectory() {
      var parent = Path.GetDirectoryName(TrimEndingSeparators(_path));

      if (!string.IsNullOrEmpty(parent))
        Directory.CreateDirectory(parent);
    }

    public FileSystemPath Combine(FileSystemPath? other) {
      return other == null ? throw new ArgumentNullException(nameof(other)) : new FileSystemPath(Path.Combine(_path, other._path));
    }

    public FileSystemPath Combine(string? other) {
      return Combine(new FileSystemPath(other));
    }

    public static FileSystemPath operator /(FileSystemPath? left, FileSystemPath? right) {
      if (left == null)
        throw new ArgumentNullException(nameof(left));

      return left.Combine(right);
    }

    public static implicit operator FileSystemPath?(string? path) {
      return path == null ? null : new FileSystemPath(path);
    }

    public static implicit operator string(FileSystemPath? path) {
      return path?._path ?? string.Empty;
    }

    public bool Equals(FileSystemPath? other) {
      return other is not null && string.Equals(NormalizeForComparison(_path), NormalizeForComparison(other._path));
    }

    public override bool Equals(object? obj) {
      return obj is FileSystemPath other && Equals(other);
    }

    public override int GetHashCode() {
      return GetPathComparer().GetHashCode(NormalizeForComparison(_path));
    }

    public static bool operator ==(FileSystemPath? left, FileSystemPath? right) {
      if (ReferenceEquals(left, right))
        return true;

      if (left is null || right is null)
        return false;

      return left.Equals(right);
    }

    public static bool operator !=(FileSystemPath? left, FileSystemPath? right) {
      return !(left == right);
    }

    public override string ToString() {
      return _path;
    }

    private static string NormalizeSeparators(string path) {
      return path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
    }

    private static string NormalizeForComparison(string path) {
      return NormalizeSeparators(path);
    }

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

    private static bool IsDirectorySeparator(char character) {
      return character == Path.DirectorySeparatorChar || character == Path.AltDirectorySeparatorChar;
    }

    private static StringComparer GetPathComparer() {
      return Path.DirectorySeparatorChar == CORRECT_PATH_SEPARATOR
        ? StringComparer.OrdinalIgnoreCase
        : StringComparer.Ordinal;
    }
  }
}
