using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Unicorn
{
    public unsafe class EntityRegistry : IDisposable, ISerializable
    {
        internal List<ISparseSet> _componentPools;
        private SparseSet<EntityId> _entities;
        internal unsafe ComponentSet* _componentSets;

        private ushort _nextEntity;
        private Queue<EntityId> _deletedEntities;
        private int _maxEntities;

        public EntityRegistry(int maxEntities)
        {
            _entities = new SparseSet<EntityId>(maxEntities);
            _maxEntities = maxEntities;
            _componentSets = (ComponentSet*)Marshal.AllocHGlobal(sizeof(ComponentSet) * maxEntities);
            for (int i = 0; i < maxEntities; i++)
            {
                *(_componentSets + i) = default(ComponentSet);
            }

            _nextEntity = 0;
            _deletedEntities = new Queue<EntityId>();

            _componentPools = new List<ISparseSet>(ComponentId.NumComponents);

            for (int i = 0; i < ComponentId.NumComponents; i++)
            {
                Type genericType = typeof(SparseSet<>);
                Type componentType = ComponentId.GetType(i);
                Type specificType = genericType.MakeGenericType(componentType);

                // todo custom initial poolsize and resize when overflow
                ISparseSet sparseSet = (ISparseSet)Activator.CreateInstance(specificType, 500);
                _componentPools.Add(sparseSet);
            }

        }

        public EntityId CreateEntity()
        {
            if (_deletedEntities.Count > 0)
            {
                EntityId entityId = _deletedEntities.Dequeue();
                entityId.Version++;
                _entities.Add(entityId.Id, entityId);
                return entityId;
            }

            Debug.Assert(_nextEntity < _maxEntities);

            EntityId newId = new EntityId(_nextEntity, 1);
            _nextEntity++;
            _entities.Add(newId.Id, newId);
            return newId;
        }

        internal EntityId FindEntity(ushort id)
        {
            if (!_entities.TryGet(id, out EntityId entityId))
            {
                Debug.Fail(string.Format("Cannot find entity with id {0}", id));
            }
            return entityId;
        }

        public bool Exists(EntityId entity)
        {
            if (!entity.HasValue()) return false;
            if (_entities.TryGet(entity.Id, out var existing))
            {
                return existing.Version == entity.Version;
            }
            return false;
        }

        public void AddComponent<T>(EntityId entity, in T component = default) where T : unmanaged, IComponent
        {
            SparseSet<T> pool = (SparseSet<T>)_componentPools[ComponentId<T>.Id];
            pool.Add(entity.Id, component);
            (_componentSets + entity.Id)->Add<T>();
        }

        public void AddComponent(EntityId entity, int componentId)
        {
            ISparseSet pool = _componentPools[componentId];
            pool.Add(entity.Id);
            (_componentSets + entity.Id)->Add(componentId);
        }

        public void SerializeReadComponent(EntityId entity, ISerializer serializer)
        {
            Debug.Assert(serializer.SerializationMode == SerializationMode.Read);
            int componentId = 0;
            serializer.Serialize(ref componentId);

            if (!HasComponent(entity, componentId))
            {
                AddComponent(entity, componentId);
            }

            ISparseSet pool = _componentPools[componentId];
            pool.SerializeMemeber(entity.Id, serializer);
        }
        public void SerializeWriteComponent(EntityId entity, int componentId, ISerializer serializer)
        {
            Debug.Assert(serializer.SerializationMode == SerializationMode.Write);
            Debug.Assert(HasComponent(entity, componentId));

            serializer.Serialize(ref componentId);

            ISparseSet pool = _componentPools[componentId];
            pool.SerializeMemeber(entity.Id, serializer);
        }

        public bool HasComponent<T>(EntityId entity) where T : unmanaged, IComponent
        {
            return (_componentSets + entity.Id)->Contains<T>();
        }
        public bool HasComponent(EntityId entity, int componentId)
        {
            return (_componentSets + entity.Id)->Contains(componentId);
        }

        public bool TryGetComponent<T>(EntityId entity, out T component) where T : unmanaged, IComponent
        {
            if (!HasComponent<T>(entity))
            {
                component = default;
                return false;
            }

            component = GetComponent<T>(entity);
            return true;
        }

        public bool TryGetComponentPtr<T>(EntityId entity, out T* component) where T : unmanaged, IComponent
        {
            if (!HasComponent<T>(entity))
            {
                component = null;
                return false;
            }

            component = GetComponentPtr<T>(entity);
            return true;
        }

        public T GetComponent<T>(EntityId entity) where T : unmanaged, IComponent
        {
            Debug.Assert(Exists(entity));
            Debug.Assert(HasComponent<T>(entity));

            SparseSet<T> pool = (SparseSet<T>)_componentPools[ComponentId<T>.Id];
            return pool.Get(entity.Id);
        }

        public unsafe T* GetComponentPtr<T>(EntityId entity) where T : unmanaged, IComponent
        {
            Debug.Assert(Exists(entity));
            Debug.Assert(HasComponent<T>(entity));

            SparseSet<T> pool = (SparseSet<T>)_componentPools[ComponentId<T>.Id];
            return pool.GetPtr(entity.Id);
        }

        public unsafe T* GetOrAddComponent<T>(EntityId entity) where T : unmanaged, IComponent
        {
            Debug.Assert(Exists(entity));
            if (!HasComponent<T>(entity))
            {
                AddComponent<T>(entity);
            }
            return GetComponentPtr<T>(entity);
        }

        public void RemoveComponent<T>(EntityId entity) where T : unmanaged, IComponent
        {
            Debug.Assert(Exists(entity));

            SparseSet<T> pool = (SparseSet<T>)_componentPools[ComponentId<T>.Id];
            pool.Remove(entity.Id);
            (_componentSets + entity.Id)->Remove(ComponentId<T>.Id);
        }

        public void RemoveComponent(EntityId entity, int componentId)
        {
            Debug.Assert(Exists(entity));

            ISparseSet pool = _componentPools[componentId];
            pool.Remove(entity.Id);
            (_componentSets + entity.Id)->Remove(componentId);
        }

        public int Size<T>() where T : unmanaged, IComponent
        {
            return _componentPools[ComponentId<T>.Id].Size;
        }

        public void Destroy(EntityId entity)
        {
            Debug.Assert(Exists(entity));

            foreach (var pool in _componentPools)
            {
                pool.Remove(entity.Id);
            }

            _entities.Remove(entity.Id);
            (_componentSets + entity.Id)->Clear();
            _deletedEntities.Enqueue(entity);
        }

        public View<T1> View<T1>(ComponentSet exclude = default, ComponentSet any = default) where T1 : unmanaged, IComponent
        {
            return new View<T1>(this, exclude, any);
        }
        public View<T1, T2> View<T1, T2>(ComponentSet exclude = default, ComponentSet any = default) where T1 : unmanaged, IComponent where T2 : unmanaged, IComponent
        {
            return new View<T1, T2>(this, exclude, any);
        }
        public View<T1, T2, T3> View<T1, T2, T3>(ComponentSet exclude = default, ComponentSet any = default) where T1 : unmanaged, IComponent where T2 : unmanaged, IComponent where T3 : unmanaged, IComponent
        {
            return new View<T1, T2, T3>(this, exclude, any);
        }

        public void Dispose()
        {
            Marshal.FreeHGlobal((IntPtr)_componentSets);
            foreach (ISparseSet ss in _componentPools)
            {
                ss.Dispose();
            }
            _componentPools.Clear();
            _entities.Dispose();
            _entities = null;
            _componentPools = null;
            _deletedEntities.Clear();
            _deletedEntities = null;
        }

        // max entities, component pools, etc. have to have been set up correctly anyways
        public void Serialize(ISerializer serializer)
        {
            _entities.Serialize(serializer);

            foreach (var pool in _componentPools)
            {
                pool.Serialize(serializer);
            }

            var entitiesAsSparse = _entities as ISparseSet;
            for (ushort i = 0; i < _entities.Size; i++)
            {
                entitiesAsSparse._getSparseIndex(i, out var ind);
                _componentSets[ind].Serialize(serializer);
            }

            serializer.Serialize(ref _nextEntity);

            if (serializer.SerializationMode == SerializationMode.Write)
            {
                int size = _deletedEntities.Count;
                serializer.Serialize(ref size);

                for (int i = 0; i < size; i++)
                {
                    EntityId next = _deletedEntities.Dequeue();
                    next.Serialize(serializer);
                    _deletedEntities.Enqueue(next);
                }
            }
            else
            {
                int size = 0;
                serializer.Serialize(ref size);

                _deletedEntities.Clear();
                for (int i = 0; i < size; i++)
                {
                    EntityId next = default;
                    next.Serialize(serializer);
                    _deletedEntities.Enqueue(next);
                }
            }

        }
    }
}
