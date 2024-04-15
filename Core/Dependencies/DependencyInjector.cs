using System;
using System.Collections.Generic;
using System.Reflection;

namespace Unicorn
{
    public interface IDestructableDependency
    {
        void Destroy();
    }
    public interface IInitializableDependency
    {
        void Init();
    }
    public interface ILateInitializableDependency
    {
        void LateInit();
    }
    public interface IStartableDependency
    {
        void Start();
    }
    public sealed class DependencyFlag : Attribute { }
    public class DependencyInjector
    {
        private Dictionary<Type, object> _injections;

        public DependencyInjector()
        {
            _injections = new Dictionary<Type, object>();
        }

        public DependencyInjector RegisterDependency(object obj, Type type)
        {
            _injections.Add(type, obj);
            return this;
        }
        public DependencyInjector RegisterDependency<T>(T obj)
        {
            _injections.Add(typeof(T), obj);
            return this;
        }

        public void Inject(object to)
        {
            Type injecteeType = to.GetType();
            foreach (FieldInfo field in injecteeType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (field.GetCustomAttribute<DependencyFlag>() == null)
                    continue;
                foreach (var pair in _injections)
                {
                    if (field.FieldType.IsAssignableFrom(pair.Key))
                    { 
                        field.SetValue(to, pair.Value);
                        break;
                    }
                }

            }
        }

        public T Get<T>()
        {
            return (T)Get(typeof(T));
        }

        public object Get(Type type)
        {
            return _injections[type];
        }

        public void Init()
        {
            foreach (object injection in _injections.Values)
            {
                if (injection is IInitializableDependency dep)
                    dep.Init();
            }
        }
        public void LateInit()
        {
            foreach (object injection in _injections.Values)
            {
                if (injection is ILateInitializableDependency dep)
                    dep.LateInit();
            }
        }
        public void Start()
        {
            foreach (object injection in _injections.Values)
            {
                if (injection is IStartableDependency dep)
                    dep.Start();
            }
        }

        public void Connect()
        {
            foreach (object injection in _injections.Values)
            {
                Inject(injection);
            }
        }

        public void Destroy()
        {
            foreach (object injection in _injections.Values)
            {
                if (injection is IDestructableDependency dep)
                    dep.Destroy(); 
            }
            _injections.Clear();
            _injections = null;
        }
    }
}
