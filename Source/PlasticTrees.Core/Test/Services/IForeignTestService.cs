using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlasticTrees.Services {
  public interface IForeignTestService {
    int Add(params int[] numbers);
  }
}
