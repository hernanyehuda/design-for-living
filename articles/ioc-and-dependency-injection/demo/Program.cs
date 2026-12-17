using System.Collections.Generic;
using System.Linq;
using System;

namespace ConsoleApplication5
{
    class Program
    {
        static void Main()
        {
          var resolver = new Resolver();
            resolver.Register<Till, Till>();
            // Register only one payment method per interface.
            resolver.Register<ITender, CreditCard>();
            var till = resolver.Resolve<Till>();
            var message = till.Charge();
            Console.WriteLine(message);


        }
    }

    public class Resolver
    {
      private Dictionary<Type, Type> _map = new Dictionary<Type, Type>();
        public T Resolve<T>()
        {
            return (T)Resolve(typeof(T));
        }

        private object Resolve(Type typeToResolve)
        {
            Type resolvedType;
            try
            {
                resolvedType = _map[typeToResolve];
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Could not find {0}", typeToResolve.FullName));
            }
            var firstConstructor = resolvedType.GetConstructors().First();
            var constructorParameters = firstConstructor.GetParameters();
            if (!constructorParameters.Any())
            {
                return Activator.CreateInstance(resolvedType);
            }

            IList<object> parameters = constructorParameters.Select(constructorParameter => Resolve(constructorParameter.ParameterType)).ToList();
            return firstConstructor.Invoke(parameters.ToArray());
        }

        public void Register<TFrom, TTo>()
        {
            _map.Add(typeof(TFrom), typeof(TTo));
        }
    }

    public class Till
    {
        private readonly ITender _tender;

        public Till(ITender tender)
        {
            _tender = tender;
        }

        public string Charge()
        {
            return _tender.Charge();
        }
    }

    public class CreditCard : ITender
    {
        public string Charge()
        {
            return "CreditCard";
        }
    }
    public class Cash : ITender
    {
        public string Charge()
        {
            return "Cash";
        }
    }

    public interface ITender
    {
        string Charge();
    }
}
