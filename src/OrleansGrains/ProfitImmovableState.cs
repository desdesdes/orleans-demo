using Orleans;
using OrleansGrainInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrleansGrains;

public class ProfitImmovableState : Grain, IProfitImmovableState
{
    public Task<string> GetData()
    {
        throw new NotImplementedException();
    }

    public Task SetData(string name)
    {
        throw new NotImplementedException();
    }
}
