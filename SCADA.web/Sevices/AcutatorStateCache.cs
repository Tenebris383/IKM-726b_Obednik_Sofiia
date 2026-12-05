using System.Collections.Concurrent;
using Sensors.Entities;
namespace SCADA.web.Sevices
{
    public class AcutatorStateCache
    {
        private readonly ConcurrentDictionary<string, AcutatorState> _states = new();

        public void Update(AcutatorState state)
        {
            _states[state.Topic] = state;
        }

        public List<AcutatorState> GetAll()
        {
            return _states.Values.ToList();
        }
    }
}
