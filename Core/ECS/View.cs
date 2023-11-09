namespace Unicorn
{
    public struct View<T1> where T1 : unmanaged, IComponent
    {
        private ComponentSet _exclude;
        private ComponentSet _any;
        private bool _hasExclude;
        private bool _hasAny;


        private int _index;
        private ISparseSet _componentIterator;
        private EntityRegistry _entityRegistry;

        public View(EntityRegistry registry, ComponentSet exclude, ComponentSet any)
        {
            _exclude = exclude;
            _any = any;
            _hasExclude = !_exclude.IsEmpty();
            _hasAny = !_any.IsEmpty();

            _entityRegistry = registry;
            _componentIterator = registry._componentPools[ComponentId<T1>.Id];
            _index = _componentIterator.Size - 1;
        }

        public unsafe bool NextCopied(out EntityId entity, out T1 component1)
        {
            bool res = Next(out entity, out T1* c1ptr);
            if (!res)
            {
                component1 = default(T1);
                return false;
            }
            component1 = *c1ptr;
            return true;
        }

        public unsafe bool Next(out EntityId entity, out T1* component1)
        {
            while (_index >= 0)
            {
                _componentIterator._getDensePtr((ushort)_index, out ushort sparseIndex, out void* data);
                ComponentSet set = *(_entityRegistry._componentSets + sparseIndex);

                if (_hasAny && (!_any.Intersects(set)))
                {
                    _index--;
                    continue;
                }
                if (_hasExclude && (_exclude.Intersects(set))) 
                {
                    _index--;
                    continue;
                }

                entity = _entityRegistry.FindEntity(sparseIndex);
                component1 = (T1*)data;
                _index--;
                return true;
            }
            entity = default;
            component1 = null;
            return false;
        }
    }

    public struct View<T1, T2> where T1 : unmanaged, IComponent where T2 : unmanaged, IComponent
    {
        private ComponentSet _exclude;
        private ComponentSet _any;
        private bool _hasExclude;
        private bool _hasAny;

        private ComponentSet _allOf;

        private int _index;
        private ISparseSet _componentIterator;
        private EntityRegistry _entityRegistry;

        public View(EntityRegistry registry, ComponentSet exclude, ComponentSet any)
        {
            _exclude = exclude;
            _any = any;
            _hasExclude = !_exclude.IsEmpty();
            _hasAny = !_any.IsEmpty();

            _entityRegistry = registry;
            _componentIterator = registry.Size<T1>() < registry.Size<T2>() ? registry._componentPools[ComponentId<T1>.Id] : registry._componentPools[ComponentId<T2>.Id];
            _index = _componentIterator.Size - 1;

            _allOf = ComponentSet.Create<T1, T2>();
        }

        public unsafe bool NextCopied(out EntityId entity, out T1 component1, out T2 component2)
        {
            bool res = Next(out entity, out T1* c1ptr, out T2* c2ptr);
            if (!res)
            {
                component1 = default(T1);
                component2 = default(T2);
                return false;
            }
            component1 = *c1ptr;
            component2 = *c2ptr;
            return true;
        }

        public unsafe bool Next(out EntityId entity, out T1* component1, out T2* component2)
        {
            while (_index >= 0)
            {
                _componentIterator._getSparseIndex((ushort)_index, out ushort sparseIndex);
                ComponentSet set = *(_entityRegistry._componentSets + sparseIndex);

                if (!set.SupersetOf(_allOf))
                {
                    _index--;
                    continue;
                }
                if (_hasAny && (!_any.Intersects(set)))
                {
                    _index--;
                    continue;
                }
                if (_hasExclude && (_exclude.Intersects(set)))
                {
                    _index--;
                    continue;
                }

                entity = _entityRegistry.FindEntity(sparseIndex);
                component1 = _entityRegistry.GetComponentPtr<T1>(entity);
                component2 = _entityRegistry.GetComponentPtr<T2>(entity);
                _index--;
                return true;
            }
            entity = default;
            component1 = null;
            component2 = null;
            return false;
        }
    }
}
