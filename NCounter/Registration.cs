using NCounter.Generators;

namespace NCounter
{
    public class GeneratorCollection
    {
        public GeneratorCollection()
        {
            Register(new StringGenerator());
        }

        Dictionary<Type, Generator> _generators = new Dictionary<Type, Generator>();
        Dictionary<Type, IValueGenerator> _valueGenerator = new Dictionary<Type, IValueGenerator>();
       
        public bool ContainsPrimitive(Type t)
        {
            return _valueGenerator.ContainsKey(t);
        }

        public Generator Get(Type t)
        {
            return _generators[t];
        }

        internal IValueGenerator GetValue(Type t)
        {
            return _valueGenerator[t];
        }

        public void Register<TGen, T>() where TGen : Generator<T>, new()
        {
            _generators[typeof(T)] = new TGen();
        }

        internal void Register(IValueGenerator g)
        {
            _valueGenerator[g.TargetType] = g;
        }
    }
}
