/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;

namespace PlasticTrees.Services {
  /// <summary>
  ///   Provides extension methods for <see cref="IServiceProvider"/>
  /// </summary>
  public static class IServiceProviderEx {
    /// <summary>
    ///   Gets the service object of the specified <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">
    ///   The specified type to find.
    /// </typeparam>
    /// <param name="serviceProvider">
    ///   The service provider instance.
    /// </param>
    /// <returns>
    ///   A service object of type <typeparamref name="T"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///   Thrown if <paramref name="serviceProvider"/> is passed as <see langword="null"/>.
    /// </exception>
    /// <exception cref="NullReferenceException">
    ///   Thrown if the service provider couldn't find the service instance of type <typeparamref name="T"/>.
    /// </exception>
    public static T GetService<T>(this IServiceProvider serviceProvider) where T : class {
      if (serviceProvider is null)
        throw new ArgumentNullException(nameof(serviceProvider));

      return serviceProvider.GetService(typeof(T)) as T
        ?? throw new NullReferenceException(PrivateErrorHelpers.Format(SR.ServiceIsUnregistered, typeof(T).FullName));
    }
  }
}
