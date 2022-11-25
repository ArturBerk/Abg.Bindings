using System.Collections.Generic;
using System.Linq;

namespace Abg.Bindings
{
    public static class ChangeNotification
    {
        private static IChangeNotificationStrategy[] strategies;

        public static IChangeNotificationStrategy[] Strategies => strategies;

        static ChangeNotification()
        {
            strategies = new[]
            {
                ObservableChangeNotificationStrategy.Default
            };
        }

        public static void AddStrategies(IEnumerable<IChangeNotificationStrategy> strategiesToAdd)
        {
            strategies = strategies.Concat(strategiesToAdd).ToArray();
        }
        
        public static void AddStrategies(params IChangeNotificationStrategy[] strategiesToAdd)
        {
            strategies = strategies.Concat(strategiesToAdd).ToArray();
        }
    }
}