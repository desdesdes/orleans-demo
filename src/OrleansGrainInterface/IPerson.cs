using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrleansGrainInterface;

public interface IPerson : IGrainWithIntegerKey
{
    Task ChangeName(string name);
    Task<string> GetName();
    Task<int> NumberOfTimesChanged();

    Task SetPartner(IPerson partner);
    Task<IPerson?> GetPartner();
    Task RegisterForNameChange(INameChangeObserver observer);
}
