using System.Threading.Tasks;
using Xunit;

namespace PlasticTrees {
  public class DisposableObjectTests {
    private sealed class MyDisposableObject : DisposableObject {
    }
    
    private sealed class MyAsyncDisposableObject : AsyncDisposableObject {
    }

    [Fact]
    public void DisposableObject_IsDisposable() {
     var obj = new MyDisposableObject();
     Assert.False(obj.IsDisposed);
     obj.Dispose();
     Assert.True(obj.IsDisposed);
    }

    [Fact]
    public async Task AsyncDisposableObject_IsDisposableAsync() {
     var obj = new MyAsyncDisposableObject();
     Assert.False(obj.IsDisposed);
     await obj.DisposeAsync();
     Assert.True(obj.IsDisposed);
    }
  }
}
