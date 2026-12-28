/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace PlasticTrees.Util {
  /// <summary>
  ///   Parses command-line arguments.
  /// </summary>
  [Obsolete("Make use of System.CommandLine or other alternatives instead.")]
  public sealed class CommandLine {
    private readonly List<string> _curArgs;

    /// <summary>
    ///   Creates a new instance of the parser using the command-line arguments provided by the runtime.
    /// </summary>
    public CommandLine()
        : this(Environment.GetCommandLineArgs()) {
    }

    /// <summary>
    ///   Creates a new instance of the parser using the provided command-line arguments.
    /// </summary>
    /// <param name="args">
    ///   The value of the command-line arguments.
    /// </param>
    public CommandLine(string[] args) =>
        _curArgs = [.. args];

    /// <summary>
    ///   Sets the current command-line arguments with the newly provided one.
    /// </summary>
    /// <param name="args">
    ///   The value of the command-line arguments.
    /// </param>
    public void SetCommandLineArgs(params string[] args) {
      _curArgs.Clear();
      _curArgs.AddRange(args);
    }

    /// <summary>
    ///   Tries to find the specified parameter in the command-line arguments.
    /// </summary>
    /// <param name="parm">
    ///   The value of the parameter to find.
    /// </param>
    /// <returns>
    ///   <see langword="true"/> if the specified parameter in the command-line arguments is found; otherwise <see langword="false"/>.
    /// </returns>
    public bool FindParm(string parm) {
      return _curArgs.Any(arg => arg.StartsWith(parm, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    ///   Gets the parameter's value from the command-line arguments.
    /// </summary>
    /// <param name="parm">
    ///   The value of the parameter to find and get.
    /// </param>
    /// <returns>
    ///   If the specified parameter in the command-line arguments is found, it will return the value from it; otherwise <see langword="null"/>.
    /// </returns>
    public string? GetParm(string parm) {
      return string.IsNullOrEmpty(parm) ? throw new ArgumentNullException(nameof(parm)) : (from arg in _curArgs where arg.StartsWith(parm + '=', StringComparison.OrdinalIgnoreCase) || arg.StartsWith(parm + ':', StringComparison.OrdinalIgnoreCase) select arg[(parm.Length + 1)..]).FirstOrDefault();
    }

    /// <summary>
    ///   Returns the command-line args joined as a full string.
    /// </summary>
    /// <returns>
    ///   The command-line args joined as a full string.
    /// </returns>
    public override string ToString() =>
        string.Join(" ", _curArgs);
  }
}
