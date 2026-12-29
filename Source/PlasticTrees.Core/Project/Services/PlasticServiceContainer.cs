/*
 * Copyright (c) 2026 The Plastic Trees Team
 * This file is apart of the Plastic Trees Core project,
 * which is licensed under the MIT License. See the
 * LICENSE file in the project root for more information.
 */

using System;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace PlasticTrees.Services {
  /// <summary>
  ///   Provides a disposable <see cref="IServiceContainer"/> implementation.
  /// </summary>
  public sealed class PlasticServiceContainer : IServiceContainer, IDisposable {
    private readonly Dictionary<Type, object> _services = [];
    private readonly Dictionary<Type, ServiceCreatorCallback> _lazyServices = [];

    /// <summary>
    ///   Gets whether the <see cref="PlasticServiceContainer"/> instance has been disposed.
    /// </summary>
    public bool IsDisposed { get; private set; }

    /// <summary>
    ///   Gets the parent service container.
    /// </summary>
    public IServiceContainer? ParentContainer { get; }

    /// <summary>
    ///   Creates a new <see cref="PlasticServiceContainer"/> instance with the specified parent service
    ///   container to be associated with this service container.
    /// </summary>
    /// <param name="parentContainer">
    ///   The parent service container to be associated with this instance.
    /// </param>
    public PlasticServiceContainer(IServiceContainer? parentContainer = null) {
      ParentContainer = parentContainer;
    }

    /// <summary>
    ///   Adds a service type and it's instance to the container.
    /// </summary>
    /// <param name="serviceType">
    ///   The service's type.
    /// </param>
    /// <param name="serviceInstance">
    ///   The service instance.
    /// </param>
    /// <exception cref="InvalidOperationException">
    ///   Thrown if <paramref name="serviceInstance"/>'s type is not assignable to <paramref name="serviceType"/> or
    ///   the container failed to add the service.
    /// </exception>
    public void AddService(Type serviceType, object serviceInstance) {
      if (serviceType is null)
        throw new ArgumentNullException(nameof(serviceType));
      if (serviceInstance is null)
        throw new ArgumentNullException(nameof(serviceInstance));

      var serviceInstanceType = serviceInstance.GetType();

      // validate whether the serviceInstance can be assignable to serviceType, because
      // we can't just add foreign service instances associated with serviceType, and it may
      // cause issues with users using GetService since it can return an instance with the
      // unexpected type.
      if (!serviceInstanceType.IsAssignableTo(serviceType))
        throw new InvalidOperationException(PrivateErrorHelpers.Format(SR.FailedToAddServiceBecauseInvalidType, serviceType.FullName, serviceInstanceType.FullName));

      if (_services.TryAdd(serviceType, serviceInstance))
        return;

      throw new InvalidOperationException(PrivateErrorHelpers.Format(SR.FailedToAddService, serviceType.FullName));
    }

    /// <summary>
    ///   Adds a service type and it's instance to the container.
    /// </summary>
    /// <param name="serviceType">
    ///   The service's type.
    /// </param>
    /// <param name="serviceInstance">
    ///   The service instance.
    /// </param>
    /// <param name="promote">
    ///   Sets whether to promote this request to parent service containers too.
    /// </param>
    /// <exception cref="InvalidOperationException">
    ///   Thrown if <paramref name="serviceInstance"/>'s type is not assignable to <paramref name="serviceType"/> or
    ///   the container failed to add the service.
    /// </exception>
    public void AddService(Type serviceType, object serviceInstance, bool promote) {
      if (promote)
        ParentContainer?.AddService(serviceType, serviceInstance, promote);

      AddService(serviceType, serviceInstance);
    }

    /// <summary>
    ///   Adds a service type and it's instance to the container.
    /// </summary>
    /// <param name="serviceType">
    ///   The service's type.
    /// </param>
    /// <param name="callback">
    ///   The callback object for creating the service. This allows to mark the service as
    ///   available but the service will be created upon request.
    /// </param>
    /// <exception cref="InvalidOperationException">
    ///   Thrown if the container failed to add the service.
    /// </exception>
    public void AddService(Type serviceType, ServiceCreatorCallback callback) {
      if (serviceType is null)
        throw new ArgumentNullException(nameof(serviceType));
      if (callback is null)
        throw new ArgumentNullException(nameof(callback));

      if (_lazyServices.TryAdd(serviceType, callback))
        return;

      throw new InvalidOperationException(PrivateErrorHelpers.Format(SR.FailedToAddService, serviceType.FullName));
    }

    /// <summary>
    ///   Adds a service type and it's instance to the container.
    /// </summary>
    /// <param name="serviceType">
    ///   The service's type.
    /// </param>
    /// <param name="callback">
    ///   The callback object for creating the service. This allows to mark the service as
    ///   available but the service will be created upon request.
    /// </param>
    /// <param name="promote">
    ///   Sets whether to promote this request to parent service containers too.
    /// </param>
    /// <exception cref="InvalidOperationException">
    ///   Thrown if the container failed to add the service.
    /// </exception>
    public void AddService(Type serviceType, ServiceCreatorCallback callback, bool promote) {
      if (promote)
        ParentContainer?.AddService(serviceType, callback, promote);

      AddService(serviceType, callback);
    }

    /// <summary>
    ///   Gets the service object of the specified <paramref name="serviceType"/>.
    /// </summary>
    /// <param name="serviceType">
    ///   The service's type.
    /// </param>
    /// <returns>
    ///   The service object of the type <paramref name="serviceType"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///   Thrown if <paramref name="serviceType"/> is passed as <see langword="null"/>.
    /// </exception>
    /// <exception cref="NullReferenceException">
    ///   Thrown if the service provider couldn't find the service instance of type <paramref name="serviceType"/>.
    /// </exception>
    public object GetService(Type serviceType) {
      if (serviceType is null)
        throw new ArgumentNullException(nameof(serviceType));

      object? instance = null;
      foreach (var service in _services) {
        if (service.Key != serviceType)
          continue;

        instance = service.Value;
        break;
      }

      // if it's null then try to find it in _lazyServies
      if (instance is null) {
        foreach (var service in _lazyServices) {
          if (service.Key != serviceType)
            continue;

          var callback = service.Value;
          var temporaryInstance = callback(this, serviceType);
          if (temporaryInstance is null)
            continue;

          var serviceInstanceType = temporaryInstance.GetType();

          // validate whether the serviceInstance can be assignable to serviceType, because
          // we can't just add foreign service instances associated with serviceType, and it may
          // cause issues with users using GetService since it can return an instance with the
          // unexpected type.
          if (!serviceInstanceType.IsAssignableTo(serviceType))
            continue;

          // make sure to not create a new instance when calling GetService again after successfully
          // creating the instance in the previous calls to GetService.
          if (_lazyServices.Remove(serviceType))
            AddService(serviceType, temporaryInstance);

          instance = temporaryInstance;
          break;
        }
      }

      // if it's still null then we have no choice.
      if (instance is null)
        throw new NullReferenceException(PrivateErrorHelpers.Format(SR.ServiceIsUnregistered, serviceType.FullName));

      return instance;
    }

    /// <summary>
    ///   Removes the service instance by type specified by <paramref name="serviceType"/>.
    /// </summary>
    /// <param name="serviceType">
    ///   The service instance's type to remove.
    /// </param>
    /// <exception cref="InvalidOperationException">
    ///   Thrown if the service container failed to remove the service.
    /// </exception>
    public void RemoveService(Type serviceType) {
      if (_services.Remove(serviceType))
        return;

      throw new InvalidOperationException(PrivateErrorHelpers.Format(SR.FailedToRemoveService, serviceType.FullName));
    }

    /// <summary>
    ///   Removes the service instance by type specified by <paramref name="serviceType"/>.
    /// </summary>
    /// <param name="serviceType">
    ///   The service instance's type to remove.
    /// </param>
    /// <param name="promote">
    ///   Sets whether to promote this request to parent service containers too.
    /// </param>
    /// <exception cref="InvalidOperationException">
    ///   Thrown if the service container failed to remove the service.
    /// </exception>
    public void RemoveService(Type serviceType, bool promote) {
      if (promote)
        ParentContainer?.RemoveService(serviceType, promote);
      RemoveService(serviceType);
    }

    /// <summary>
    ///   Releases every services and resources owned by this <see cref="PlasticServiceContainer"/> instance.
    /// </summary>
    public void Dispose() {
      if (IsDisposed)
        return;

      foreach (var service in _services) {
        if (service.Value is IDisposable disposable)
          disposable.Dispose();
      }
      _services.Clear();

      IsDisposed = true;
    }
  }
}
