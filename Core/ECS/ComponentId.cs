namespace Unicorn
{
    public static class ComponentId
    {
        private static Dictionary<Type, int> _idLookup;
        private static Dictionary<int, Type> _typeLookup;

        public static int NumComponents
        {
            get { return _idLookup.Count; }
        }

        public static Type GetType(int id)
        {
            return _typeLookup[id];
        }

        public static int GetId(Type type)
        {
            return _idLookup[type];
        }

        static ComponentId()
        {
            _idLookup = new Dictionary<Type, int>();
            _typeLookup = new Dictionary<int, Type>();
        }

        public static void InitializeId(Type type, int id)
        {
            _idLookup[type] = id;
            _typeLookup[id] = type;
        }
    }
    public class ComponentId<T> where T : unmanaged, IComponent
    {
        private static ComponentId<T> _instance;
        public static int Id
        {
            get
            {
#if DEBUG
                if (_instance == null)
                {
                    throw new Exception(string.Format("Uninitialized component type {0}", nameof(T)));
                }
#endif
                return _instance._id;
            }
        }

        

        private int _id;

        private ComponentId(int id)
        {
            _id = id;
        }


        public static void Initialize(int id)
        {
#if DEBUG
            if (_instance != null)
            {
                throw new Exception(string.Format("Double init for component type {0}", nameof(T)));
            }
#endif
            _instance = new ComponentId<T>(id);
            ComponentId.InitializeId(typeof(T), id);
        }
    }
}
