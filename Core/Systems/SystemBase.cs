namespace Unicorn
{
    public abstract class SystemBase
    {
        public virtual void Setup() { }
        public virtual void Tick() { }
        public virtual void OnStart() { }
    }
}
