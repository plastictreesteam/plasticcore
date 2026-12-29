using System;

namespace PlasticTrees.Services {
  public interface IDisposableTestService : ITestService2, IDisposable {
    bool IsDisposed { get; }
  }
}
