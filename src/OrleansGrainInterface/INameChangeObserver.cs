using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrleansGrainInterface;

public interface INameChangeObserver : IGrainObserver
{
    void NameChanged(string oldName, string newName);
}
