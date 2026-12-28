using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Xunit;

namespace PlasticTrees.IO {
  public class FileSystemPathTests : IDisposable {
    private static readonly char Sep = Path.DirectorySeparatorChar;

    private readonly string _tempRoot;

    public FileSystemPathTests() {
      _tempRoot = Path.Combine(
        Path.GetTempPath(),
        "FileSystemPathTests_" + Guid.NewGuid().ToString("N"));

      Directory.CreateDirectory(_tempRoot);
    }

    public void Dispose() {
      if (Directory.Exists(_tempRoot))
        Directory.Delete(_tempRoot, true);
    }

    /// <summary>Joins segments with the platform directory separator.</summary>
    private static string P(params string[] parts) {
      return string.Join(Sep.ToString(), parts);
    }

    [Fact]
    public void Constants_HaveExpectedValues() {
      #if PLATFORM_WIN32
      Assert.Equal('\\', FileSystemPath.CORRECT_PATH_SEPARATOR);
      Assert.Equal('/', FileSystemPath.INCORRECT_PATH_SEPARATOR);
      #else
      Assert.Equal('/', FileSystemPath.CORRECT_PATH_SEPARATOR);
      Assert.Equal('\\', FileSystemPath.INCORRECT_PATH_SEPARATOR);
      #endif
    }

    [Fact]
    public void DefaultConstructor_CreatesEmptyPath() {
      var path = new FileSystemPath();

      Assert.True(path.IsEmpty);
      Assert.Equal(string.Empty, path.ToString());
    }

    [Fact]
    public void StringConstructor_NullString_Throws() {
      var ex = Assert.Throws<ArgumentNullException>(() => { _ = new FileSystemPath((string?)null!); });

      Assert.Equal("path", ex.ParamName);
    }

    [Fact]
    public void CopyConstructor_NullPath_Throws() {
      var ex = Assert.Throws<ArgumentNullException>(() => { _ = new FileSystemPath((FileSystemPath?)null); });

      Assert.Equal("path", ex.ParamName);
    }

    [Fact]
    public void CopyConstructor_CopiesPath() {
      var original = new FileSystemPath(P("a", "b", "c.txt"));
      var copy = new FileSystemPath(original);

      Assert.NotSame(original, copy);
      Assert.Equal(original.ToString(), copy.ToString());
      Assert.True(original.Equals(copy));
    }

    [Theory]
    [InlineData("a/b/c")]
    [InlineData("a\\b\\c")]
    [InlineData("a/b\\c")]
    [InlineData("a\\b/c")]
    public void StringConstructor_NormalizesSeparators(string input) {
      var path = new FileSystemPath(input);

      Assert.Equal(P("a", "b", "c"), path.ToString());
    }

    [Fact]
    public void StringConstructor_EmptyString_IsEmpty() {
      Assert.True(new FileSystemPath("").IsEmpty);
    }

    [Fact]
    public void Name_ReturnsFileName() {
      var path = new FileSystemPath(P("folder", "file.txt"));

      Assert.Equal("file.txt", path.Name);
    }

    [Fact]
    public void Name_IgnoresTrailingSeparator() {
      var path = new FileSystemPath(P("folder", "sub") + Sep);

      Assert.Equal("sub", path.Name);
    }

    [Fact]
    public void Name_IgnoresMultipleTrailingSeparators() {
      var path = new FileSystemPath(P("folder", "sub") + Sep + Sep);

      Assert.Equal("sub", path.Name);
    }

    [Fact]
    public void Name_EmptyPath_ReturnsEmptyString() {
      Assert.Equal(string.Empty, new FileSystemPath().Name);
    }

    [Theory]
    [InlineData("file.txt", ".txt")]
    [InlineData("file", "")]
    [InlineData("archive.tar.gz", ".gz")]
    public void Extension_ReturnsExpectedValue(string fileName, string expected) {
      var path = new FileSystemPath(P("folder", fileName));

      Assert.Equal(expected, path.Extension);
    }

    [Theory]
    [InlineData("file.txt", "file")]
    [InlineData("file", "file")]
    [InlineData("archive.tar.gz", "archive.tar")]
    public void FileNameWithoutExtension_ReturnsExpectedValue(string fileName, string expected) {
      var path = new FileSystemPath(P("folder", fileName));

      Assert.Equal(expected, path.FileNameWithoutExtension);
    }

    [Fact]
    public void FullPath_RelativePath_ReturnsAbsolutePath() {
      var path = new FileSystemPath(P("some", "relative", "path.txt"));

      Assert.True(Path.IsPathRooted(path.FullPath));
      Assert.Equal(Path.GetFullPath(P("some", "relative", "path.txt")), path.FullPath);
    }

    [Fact]
    public void FullPath_AbsolutePath_ReturnsSamePath() {
      var absolute = Path.Combine(_tempRoot, "file.txt");
      var path = new FileSystemPath(absolute);

      Assert.Equal(Path.GetFullPath(absolute), path.FullPath);
    }

    [Fact]
    public void Root_AbsolutePath_ReturnsRoot() {
      var path = new FileSystemPath(_tempRoot);

      Assert.Equal(Path.GetPathRoot(_tempRoot), path.Root);
      Assert.False(string.IsNullOrEmpty(path.Root));
    }

    [Fact]
    public void Root_RelativePath_ReturnsEmptyString() {
      var path = new FileSystemPath(P("relative", "path"));

      Assert.Equal(string.Empty, path.Root);
    }

    [Fact]
    public void IsRooted_AbsolutePath_ReturnsTrue() {
      Assert.True(new FileSystemPath(_tempRoot).IsRooted);
    }

    [Fact]
    public void IsRooted_RelativePath_ReturnsFalse() {
      Assert.False(new FileSystemPath(P("relative", "path")).IsRooted);
    }

    [Fact]
    public void IsRooted_EmptyPath_ReturnsFalse() {
      Assert.False(new FileSystemPath().IsRooted);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("a", false)]
    [InlineData(" ", false)]
    public void IsEmpty_ReturnsExpectedValue(string input, bool expected) {
      Assert.Equal(expected, new FileSystemPath(input).IsEmpty);
    }

    [Fact]
    public void Parent_ReturnsContainingDirectory() {
      var path = new FileSystemPath(P("a", "b", "c.txt"));

      Assert.Equal(P("a", "b"), path.Parent.ToString());
    }

    [Fact]
    public void Parent_IgnoresTrailingSeparator() {
      var path = new FileSystemPath(P("a", "b") + Sep);

      Assert.Equal("a", path.Parent.ToString());
    }

    [Fact]
    public void Parent_SingleSegment_ReturnsEmptyPath() {
      var path = new FileSystemPath("a");

      Assert.True(path.Parent.IsEmpty);
    }

    [Fact]
    public void Parent_OfRoot_ReturnsEmptyPath() {
      var root = new FileSystemPath(Path.GetPathRoot(_tempRoot)!);

      Assert.True(root.Parent.IsEmpty);
    }

    [Fact]
    public void Parent_Chained_WalksUpTheTree() {
      var path = new FileSystemPath(P("a", "b", "c", "d.txt"));

      Assert.Equal(P("a", "b"), path.Parent.Parent.ToString());
    }

    [Fact]
    public void ExistingFile_IsReportedAsFile() {
      var filePath = Path.Combine(_tempRoot, "file.txt");
      File.WriteAllText(filePath, "content");

      var path = new FileSystemPath(filePath);

      Assert.True(path.Exists());
      Assert.True(path.IsFile());
      Assert.True(path.FileExists());
      Assert.False(path.IsDirectory());
      Assert.False(path.DirectoryExists());
    }

    [Fact]
    public void ExistingDirectory_IsReportedAsDirectory() {
      var path = new FileSystemPath(_tempRoot);

      Assert.True(path.Exists());
      Assert.True(path.IsDirectory());
      Assert.True(path.DirectoryExists());
      Assert.False(path.IsFile());
      Assert.False(path.FileExists());
    }

    [Fact]
    public void MissingPath_DoesNotExist() {
      var path = new FileSystemPath(Path.Combine(_tempRoot, "does-not-exist"));

      Assert.False(path.Exists());
      Assert.False(path.IsFile());
      Assert.False(path.IsDirectory());
      Assert.False(path.FileExists());
      Assert.False(path.DirectoryExists());
    }

    [Fact]
    public void CreateDirectory_CreatesNestedDirectories() {
      var target = Path.Combine(_tempRoot, "a", "b", "c");
      var path = new FileSystemPath(target);

      path.CreateDirectory();

      Assert.True(Directory.Exists(target));
    }

    [Fact]
    public void CreateDirectory_CalledTwice_DoesNotThrow() {
      var path = new FileSystemPath(Path.Combine(_tempRoot, "dir"));

      path.CreateDirectory();
      var ex = Record.Exception(() => path.CreateDirectory());

      Assert.Null(ex);
      Assert.True(path.DirectoryExists());
    }

    [Fact]
    public void CreateParentDirectory_CreatesParentButNotLeaf() {
      var parentDir = Path.Combine(_tempRoot, "x", "y");
      var leaf = Path.Combine(parentDir, "file.txt");
      var path = new FileSystemPath(leaf);

      path.CreateParentDirectory();

      Assert.True(Directory.Exists(parentDir));
      Assert.False(File.Exists(leaf));
      Assert.False(Directory.Exists(leaf));
    }

    [Fact]
    public void CreateParentDirectory_TrailingSeparator_CreatesParentOfDirectory() {
      var parentDir = Path.Combine(_tempRoot, "p");
      var target = Path.Combine(parentDir, "child") + Sep;
      var path = new FileSystemPath(target);

      path.CreateParentDirectory();

      Assert.True(Directory.Exists(parentDir));
      Assert.False(Directory.Exists(Path.Combine(parentDir, "child")));
    }

    [Fact]
    public void CreateParentDirectory_NoParent_DoesNotThrow() {
      var path = new FileSystemPath("file-without-parent.txt");

      var ex = Record.Exception(() => path.CreateParentDirectory());

      Assert.Null(ex);
    }

    [Fact]
    public void Combine_Path_JoinsSegments() {
      var left = new FileSystemPath("a");
      var right = new FileSystemPath("b");

      Assert.Equal(P("a", "b"), left.Combine(right).ToString());
    }

    [Fact]
    public void Combine_String_JoinsSegments() {
      var left = new FileSystemPath("a");

      Assert.Equal(P("a", "b"), left.Combine("b").ToString());
    }

    [Fact]
    public void Combine_String_NormalizesSeparators() {
      var left = new FileSystemPath("a");

      Assert.Equal(P("a", "b", "c"), left.Combine("b/c").ToString());
    }

    [Fact]
    public void Combine_DoesNotMutateOperands() {
      var left = new FileSystemPath("a");
      var right = new FileSystemPath("b");

      left.Combine(right);

      Assert.Equal("a", left.ToString());
      Assert.Equal("b", right.ToString());
    }

    [Fact]
    public void Combine_EmptyLeft_ReturnsRight() {
      var left = new FileSystemPath();

      Assert.Equal("b", left.Combine("b").ToString());
    }

    [Fact]
    public void Combine_EmptyRight_ReturnsLeft() {
      var left = new FileSystemPath("a");

      Assert.Equal("a", left.Combine(new FileSystemPath()).ToString());
    }

    [Fact]
    public void Combine_RootedRight_ReplacesLeft() {
      var left = new FileSystemPath("a");
      var right = new FileSystemPath(_tempRoot);

      Assert.Equal(_tempRoot, left.Combine(right).ToString());
    }

    [Fact]
    public void Combine_NullPath_Throws() {
      var path = new FileSystemPath("a");

      var ex = Assert.Throws<ArgumentNullException>(() => path.Combine((FileSystemPath?)null));

      Assert.Equal("other", ex.ParamName);
    }

    [Fact]
    public void Combine_NullString_Throws() {
      var path = new FileSystemPath("a");

      Assert.Throws<ArgumentNullException>(() => path.Combine((string?)null!));
    }

    [Fact]
    public void DivisionOperator_CombinesPaths() {
      var left = new FileSystemPath("a");
      var right = new FileSystemPath("b");

      Assert.Equal(P("a", "b"), (left / right).ToString());
    }

    [Fact]
    public void DivisionOperator_AcceptsStringOnRight() {
      var left = new FileSystemPath("a");

      Assert.Equal(P("a", "b"), (left / "b").ToString());
    }

    [Fact]
    public void DivisionOperator_AcceptsStringOnLeft() {
      var right = new FileSystemPath("b");

      Assert.Equal(P("a", "b"), ("a" / right).ToString());
    }

    [Fact]
    public void DivisionOperator_CanBeChained() {
      var result = new FileSystemPath("a") / "b" / "c.txt";

      Assert.Equal(P("a", "b", "c.txt"), result.ToString());
    }

    [Fact]
    public void DivisionOperator_NullLeft_Throws() {
      FileSystemPath? left = null;
      var right = new FileSystemPath("b");

      var ex = Assert.Throws<ArgumentNullException>(() => left / right);

      Assert.Equal("left", ex.ParamName);
    }

    [Fact]
    public void DivisionOperator_NullRight_Throws() {
      var left = new FileSystemPath("a");
      FileSystemPath? right = null;

      Assert.Throws<ArgumentNullException>(() => left / right);
    }

    [Fact]
    public void ImplicitConversion_FromString_CreatesPath() {
      FileSystemPath? path = "a/b";

      Assert.Equal(P("a", "b"), path?.ToString());
    }

    [Fact(Skip = "Nullable assignments to FileSystemPath has been removed.")]
    public void ImplicitConversion_FromNullString_ReturnsNull() {
      string? input = null;

      FileSystemPath? path = input!;

      Assert.Null(path);
    }

    [Fact]
    public void ImplicitConversion_ToString_ReturnsInnerPath() {
      var path = new FileSystemPath("a/b");

      string result = path;

      Assert.Equal(P("a", "b"), result);
    }

    [Fact]
    public void ImplicitConversion_ToStringFromNull_ReturnsNull() {
      FileSystemPath? path = null;

      string result = path;

      Assert.True(string.IsNullOrEmpty(result));
    }

    [Fact]
    public void Equals_SamePath_ReturnsTrue() {
      var a = new FileSystemPath(P("a", "b"));
      var b = new FileSystemPath(P("a", "b"));

      Assert.True(a.Equals(b));
      Assert.True(b.Equals(a));
    }

    [Fact]
    public void Equals_DifferentSeparatorStyles_ReturnsTrue() {
      var a = new FileSystemPath("a/b/c");
      var b = new FileSystemPath("a\\b\\c");

      Assert.True(a.Equals(b));
    }

    [Fact]
    public void Equals_DifferentPaths_ReturnsFalse() {
      var a = new FileSystemPath("a");
      var b = new FileSystemPath("b");

      Assert.False(a.Equals(b));
    }

    [Fact]
    public void Equals_NullPath_ReturnsFalse() {
      var a = new FileSystemPath("a");

      Assert.False(a.Equals(null));
    }

    [Fact]
    public void Equals_Object_BoxedEqualPath_ReturnsTrue() {
      var a = new FileSystemPath("a");
      object b = new FileSystemPath("a");

      Assert.True(a.Equals(b));
    }

    [Fact]
    public void Equals_Object_Null_ReturnsFalse() {
      var a = new FileSystemPath("a");

      Assert.False(a.Equals(null));
    }

    [Fact]
    [SuppressMessage("ReSharper", "SuspiciousTypeConversion.Global")]
    public void Equals_Object_DifferentType_ReturnsFalse() {
      var a = new FileSystemPath("a");

      Assert.False(a.Equals((object)"a"));
      Assert.False(a.Equals(42));
    }

    [Fact]
    public void Equals_EmptyPaths_AreEqual() {
      Assert.True(new FileSystemPath().Equals(new FileSystemPath("")));
    }

    [Fact]
    public void GetHashCode_EqualPaths_HaveEqualHashCodes() {
      var a = new FileSystemPath("a/b/c");
      var b = new FileSystemPath("a\\b\\c");

      Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void GetHashCode_IsStableAcrossCalls() {
      var a = new FileSystemPath("a/b/c");

      Assert.Equal(a.GetHashCode(), a.GetHashCode());
    }

    [Fact]
    public void EqualityOperator_SameReference_ReturnsTrue() {
      var a = new FileSystemPath("a");
      var b = a;

      Assert.True(a == b);
      Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_EqualValues_ReturnsTrue() {
      var a = new FileSystemPath("a");
      var b = new FileSystemPath("a");

      Assert.True(a == b);
      Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_DifferentValues_ReturnsFalse() {
      var a = new FileSystemPath("a");
      var b = new FileSystemPath("b");

      Assert.False(a == b);
      Assert.True(a != b);
    }

    [Fact]
    public void EqualityOperator_BothNull_ReturnsTrue() {
      FileSystemPath? a = null;
      FileSystemPath? b = null;

      Assert.True(a == b);
      Assert.False(a != b);
    }

    [Fact]
    public void EqualityOperator_OneNull_ReturnsFalse() {
      var a = new FileSystemPath("a");
      FileSystemPath? b = null;

      Assert.False(a == b);
      Assert.False(b == a);
      Assert.True(a != b);
      Assert.True(b != a);
    }

    [Fact]
    public void Paths_WorkAsDictionaryKeys() {
      var dictionary = new System.Collections.Generic.Dictionary<FileSystemPath, int> {
        [new FileSystemPath("a/b")] = 1
      };

      Assert.True(dictionary.TryGetValue(new FileSystemPath("a\\b"), out var value));
      Assert.Equal(1, value);
    }

    [Fact(Skip = "Equals is currently ordinal (case-sensitive) even on Windows, unlike GetHashCode.")]
    public void Equals_DifferingOnlyByCase_OnWindows_ReturnsTrue() {
      var a = new FileSystemPath(@"C:\Folder\File.txt");
      var b = new FileSystemPath(@"c:\folder\file.txt");

      Assert.True(a.Equals(b));
    }

    [Fact]
    public void ToString_ReturnsNormalizedPath() {
      var path = new FileSystemPath("a/b\\c.txt");

      Assert.Equal(P("a", "b", "c.txt"), path.ToString());
    }
  }
}
