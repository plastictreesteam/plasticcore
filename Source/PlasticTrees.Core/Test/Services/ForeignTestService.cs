namespace PlasticTrees.Services {
  public sealed class ForeignTestService : IForeignTestService {
    public int Add(params int[] numbers) {
      var result = 0;
      foreach (var number in numbers) {
        result += number;
      }
      return result;
    }
  }
}
