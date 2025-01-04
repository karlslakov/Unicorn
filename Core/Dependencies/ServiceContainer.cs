using System;
using System.Collections.Generic;
using System.Reflection;

namespace Unicorn
{
    public interface IDestructableService
    {
        void Destruct();
    }
    public interface IStartableService
    {
        void Start();
    }
    public interface IInitializableService
    {
        void Init();
    }
    public class ServiceContainer
    {
        private Dictionary<Type, object> _services;

        public ServiceContainer()
        {
            _services = new Dictionary<Type, object>();
        }

        public ServiceContainer RegisterService(object obj, Type type)
        {
            _services.Add(type, obj);
            return this;
        }
        public ServiceContainer RegisterService<T>(T obj)
        {
            _services.Add(typeof(T), obj);
            return this;
        }

        public T Get<T>()
        {
            return (T)Get(typeof(T));
        }

        public object Get(Type type)
        {
            return _services[type];
        }

        public void Init()
        {
            foreach (object service in _services.Values)
            {
                if (service is IInitializableService x)
                    x.Init();
            }
        }
        public void Start()
        {
            foreach (object service in _services.Values)
            {
                if (service is IStartableService x)
                    x.Start();
            }
        }

        public void Destroy()
        {
            foreach (object service in _services.Values)
            {
                if (service is IDestructableService x)
                    x.Destruct(); 
            }
            _services.Clear();
            _services = null;
        }
    }
}
