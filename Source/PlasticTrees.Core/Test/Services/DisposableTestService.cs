using System;

namespace PlasticTrees.Services {
  public sealed class DisposableTestService : IDisposableTestService {
    public bool IsDisposed { get; private set; }

    public int Add(int a, int b) {
      if (IsDisposed)
        throw new ObjectDisposedException(nameof(DisposableTestService));

      return a + b;
    }

    public void Dispose() {
      if (IsDisposed)
        return;

      IsDisposed = true;
    }
  }
}
