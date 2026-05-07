using Orleans.Concurrency;
using OrleansGrainInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrleansGrains;

public class Person : Grain, IPerson
{
    private string _name;
    private int _numberOfTimesChanged;
    private IPerson? _partner;
    private List<INameChangeObserver> _observers = new();

    public async Task ChangeName(string name)
    {
        _observers.ForEach(observer => observer.NameChanged(_name, name));

        _name = name;
        _numberOfTimesChanged++;

        Console.WriteLine($"Name changed to {_name}, number of times changed: {_numberOfTimesChanged}");
    }

    public Task<string> GetName()
    {
        return Task.FromResult(_name);
    }

    public Task<IPerson?> GetPartner()
    {
        return Task.FromResult(_partner);
    }

    public Task<int> NumberOfTimesChanged()
    {
        return Task.FromResult(_numberOfTimesChanged);
    }

    public Task RegisterForNameChange(INameChangeObserver observer)
    {
        _observers.Add(observer);
        return Task.CompletedTask;
    }

    public Task SetPartner(IPerson partner)
    {
        _partner = partner;
        return Task.CompletedTask;
    }
}
