using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xunit;

namespace PlasticTrees.Services {
  public sealed class ServiceContainerTests {
    [Fact]
    public void ServiceContainer_AddAndGetServiceInstance() {
      using var serviceContainer = new PlasticServiceContainer();

      var expectedService = new TestService();
      serviceContainer.AddService(typeof(ITestService), expectedService);

      var testService = serviceContainer.GetService(typeof(ITestService));

      Assert.NotNull(testService);
      Assert.Same(expectedService, testService);
      Assert.Equal(2, ((ITestService)testService).Add(1, 1));
    }

    [Fact]
    public void ServiceContainer_CannotAddForeignServiceInstance() {
      using var serviceContainer = new PlasticServiceContainer();

      Assert.Throws<InvalidOperationException>(
        () => serviceContainer.AddService(typeof(ITestService), new ForeignTestService())
      );

      Assert.Throws<NullReferenceException>(
        () => serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CannotRegisterDuplicateService() {
      using var serviceContainer = new PlasticServiceContainer();

      serviceContainer.AddService(typeof(ITestService), new TestService());

      Assert.Throws<InvalidOperationException>(
        () => serviceContainer.AddService(typeof(ITestService), new TestService())
      );
    }

    [Fact]
    public void ServiceContainer_CannotRegisterNullServiceType() {
      using var serviceContainer = new PlasticServiceContainer();

      Assert.Throws<ArgumentNullException>(
        () => serviceContainer.AddService(null!, new TestService())
      );
    }

    [Fact]
    public void ServiceContainer_CannotRegisterNullServiceInstance() {
      using var serviceContainer = new PlasticServiceContainer();

      Assert.Throws<ArgumentNullException>(
        () => serviceContainer.AddService(typeof(ITestService), null!)
      );
    }

    [Fact]
    public void ServiceContainer_CannotRegisterNullCallback() {
      using var serviceContainer = new PlasticServiceContainer();

      Assert.Throws<ArgumentNullException>(
        () => serviceContainer.AddService(typeof(ITestService), (ServiceCreatorCallback)null!)
      );
    }

    [Fact]
    public void ServiceContainer_CannotGetServiceWithNullType() {
      using var serviceContainer = new PlasticServiceContainer();

      Assert.Throws<ArgumentNullException>(
        () => serviceContainer.GetService(null!)
      );
    }

    [Fact]
    public void ServiceContainer_CannotGetUnregisteredService() {
      using var serviceContainer = new PlasticServiceContainer();

      Assert.Throws<NullReferenceException>(
        () => serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CanRegisterAndGetLazyService() {
      using var serviceContainer = new PlasticServiceContainer();

      var callbackInvoked = false;

      serviceContainer.AddService(
        typeof(ITestService),
        (_, _) => {
          callbackInvoked = true;
          return new TestService();
        }
      );

      Assert.False(callbackInvoked);

      var testService = serviceContainer.GetService(typeof(ITestService));

      Assert.True(callbackInvoked);
      Assert.NotNull(testService);
      Assert.IsType<TestService>(testService);
      Assert.Equal(2, ((ITestService)testService).Add(1, 1));
    }

    [Fact]
    public void ServiceContainer_LazyServiceIsCreatedOnlyOnce() {
      using var serviceContainer = new PlasticServiceContainer();

      var callbackCount = 0;

      serviceContainer.AddService(
        typeof(ITestService),
        (_, _) => {
          callbackCount++;
          return new TestService();
        }
      );

      var firstInstance = serviceContainer.GetService(typeof(ITestService));
      var secondInstance = serviceContainer.GetService(typeof(ITestService));

      Assert.Equal(1, callbackCount);
      Assert.Same(firstInstance, secondInstance);
    }

    [Fact]
    public void ServiceContainer_LazyServiceCallbackReturningNullThrows() {
      using var serviceContainer = new PlasticServiceContainer();

      serviceContainer.AddService(
        typeof(ITestService),
        (_, _) => null!
      );

      Assert.Throws<NullReferenceException>(
        () => serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_LazyServiceCallbackReturningForeignInstanceThrows() {
      using var serviceContainer = new PlasticServiceContainer();

      serviceContainer.AddService(
        typeof(ITestService),
        (_, _) => new ForeignTestService()
      );

      Assert.Throws<NullReferenceException>(
        () => serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CanRemoveService() {
      using var serviceContainer = new PlasticServiceContainer();

      serviceContainer.AddService(typeof(ITestService), new TestService());

      serviceContainer.RemoveService(typeof(ITestService));

      Assert.Throws<NullReferenceException>(
        () => serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CannotRemoveUnregisteredService() {
      using var serviceContainer = new PlasticServiceContainer();

      Assert.Throws<InvalidOperationException>(
        () => serviceContainer.RemoveService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CanRemoveServiceAndRegisterItAgain() {
      using var serviceContainer = new PlasticServiceContainer();

      serviceContainer.AddService(typeof(ITestService), new TestService());
      serviceContainer.RemoveService(typeof(ITestService));

      var expectedService = new TestService();

      serviceContainer.AddService(typeof(ITestService), expectedService);

      Assert.Same(
        expectedService,
        serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CanAssociateParentContainer() {
      using var parentContainer = new PlasticServiceContainer();
      using var serviceContainer = new PlasticServiceContainer(parentContainer);

      Assert.Same(parentContainer, serviceContainer.ParentContainer);
    }

    [Fact]
    public void ServiceContainer_CanPromoteServiceToParentContainer() {
      using var parentContainer = new PlasticServiceContainer();
      using var serviceContainer = new PlasticServiceContainer(parentContainer);

      var expectedService = new TestService();

      serviceContainer.AddService(
        typeof(ITestService),
        expectedService,
        promote: true
      );

      Assert.Same(
        expectedService,
        parentContainer.GetService(typeof(ITestService))
      );

      Assert.Same(
        expectedService,
        serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CanPromoteLazyServiceToParentContainer() {
      using var parentContainer = new PlasticServiceContainer();
      using var serviceContainer = new PlasticServiceContainer(parentContainer);

      serviceContainer.AddService(
        typeof(ITestService),
        (_, _) => new TestService(),
        promote: true
      );

      Assert.IsType<TestService>(
        parentContainer.GetService(typeof(ITestService))
      );

      Assert.IsType<TestService>(
        serviceContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CanPromoteServiceRemovalToParentContainer() {
      using var parentContainer = new PlasticServiceContainer();
      using var serviceContainer = new PlasticServiceContainer(parentContainer);

      parentContainer.AddService(typeof(ITestService), new TestService());

      serviceContainer.AddService(typeof(ITestService), new TestService());

      serviceContainer.RemoveService(
        typeof(ITestService),
        promote: true
      );

      Assert.Throws<NullReferenceException>(
        () => serviceContainer.GetService(typeof(ITestService))
      );

      Assert.Throws<NullReferenceException>(
        () => parentContainer.GetService(typeof(ITestService))
      );
    }

    [Fact]
    public void ServiceContainer_CanDisposeDisposableServices() {
      var serviceContainer = new PlasticServiceContainer();

      Assert.False(serviceContainer.IsDisposed);

      var expectedService = new DisposableTestService();

      serviceContainer.AddService(
        typeof(IDisposableTestService),
        expectedService
      );

      var testService = (IDisposableTestService)serviceContainer.GetService(
        typeof(IDisposableTestService)
      );

      Assert.False(testService.IsDisposed);
      Assert.Equal(2, testService.Add(1, 1));

      serviceContainer.Dispose();

      Assert.True(serviceContainer.IsDisposed);
      Assert.True(testService.IsDisposed);

      Assert.Throws<ObjectDisposedException>(
        () => testService.Add(1, 1)
      );
    }

    [Fact]
    public void ServiceContainer_CanDisposeMultipleTimes() {
      var serviceContainer = new PlasticServiceContainer();

      var expectedService = new DisposableTestService();

      serviceContainer.AddService(
        typeof(IDisposableTestService),
        expectedService
      );

      serviceContainer.Dispose();
      serviceContainer.Dispose();

      Assert.True(serviceContainer.IsDisposed);
      Assert.True(expectedService.IsDisposed);
    }

    [Fact]
    public void ServiceContainer_CanDisposeWithoutRegisteredServices() {
      var serviceContainer = new PlasticServiceContainer();

      serviceContainer.Dispose();

      Assert.True(serviceContainer.IsDisposed);
    }

    [Fact]
    public void ServiceContainer_DisposesAllDisposableServices() {
      var serviceContainer = new PlasticServiceContainer();

      var firstService = new DisposableTestService();
      var secondService = new DisposableTestService();

      serviceContainer.AddService(typeof(IDisposableTestService), firstService);
      serviceContainer.AddService(typeof(ITestService), new TestService());
      serviceContainer.AddService(typeof(ITestService2), secondService);

      serviceContainer.Dispose();

      Assert.True(firstService.IsDisposed);
      Assert.True(secondService.IsDisposed);
    }
  }
}
