using CrazyWizardNotes.Buildings.Abstractions;
using CrazyWizardNotes.Work.Abstractions;
using UNet.Core.Abstractions;
using UNet.Physics.Abstractions;

namespace CrazyWizardNotes.Buildings.Realization
{
    public sealed class BuildingService : IBuildingService
    {
        private readonly IActorsCollectionService _actors;

        public BuildingService(IActorsCollectionService actors)
        {
            _actors = actors;
        }

        public IActor CreateBuilding(string buildingName, SpacePoint point)
        {
            // Здесь должна быть фабрика акторов, но для примера создаем каркас
            // В реальной реализации нужно использовать существующую фабрику или спавнер
            var frame = new BuildingFrame(buildingName, point);
            // Зарегистрировать в сервисе акторов если нужно
            return frame;
        }
    }

    public sealed class BuildingFrame : IActor, IHasSpacePoint, IRequiresResources, IRequiresWork
    {
        public string Name { get; }
        public SpacePoint SpacePoint { get; set; }

        private readonly System.Collections.Generic.Dictionary<string, int> _required = new()
        {
            ["wood"] = 10,
            ["stone"] = 5
        };
        private readonly System.Collections.Generic.Dictionary<string, int> _provided = new();

        public System.Collections.Generic.IReadOnlyDictionary<string, int> RequiredResources => _required;
        public System.Collections.Generic.IReadOnlyDictionary<string, int> ProvidedResources => _provided;
        public bool HasEnoughResources => _required.All(kv => (_provided.TryGetValue(kv.Key, out var p) ? p : 0) >= kv.Value);

        public float WorkProgress { get; private set; }
        public float WorkRequired => 100f;
        public bool IsComplete => WorkProgress >= WorkRequired && HasEnoughResources;

        public BuildingFrame(string name, SpacePoint point)
        {
            Name = name;
            SpacePoint = point;
        }

        public void ProvideResource(string resourceName, int amount)
        {
            if (!_provided.ContainsKey(resourceName))
                _provided[resourceName] = 0;
            _provided[resourceName] += amount;
        }

        public void DoWork(float amount)
        {
            if (HasEnoughResources)
                WorkProgress = System.Math.Min(WorkProgress + amount, WorkRequired);
        }

        // IActor stubs - нужно реализовать полностью в соответствии с фреймворком
        public T As<T>() where T : class => this as T;
        public bool TryAs<T>(out T result) where T : class
        {
            result = this as T;
            return result != null;
        }
    }
}
