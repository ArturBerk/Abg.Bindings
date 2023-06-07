using UnityEngine;

namespace Abg.Bindings
{
    internal static class UnityBindingExtensions
    {
        public static void ForwardDataContext(this Transform transform, object dataContext)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                var childBinding = child.GetComponent<IDataContextForwarder>();
                if (childBinding != null)
                {
                    childBinding.ForwardedDataContext = dataContext;
                }
                else
                {
                    child.ForwardDataContext(dataContext);
                }
            }
        }

        // var providers = PoolList<Binding>.Get();
        // try
        // {
        //     
        //     transform.GetComponents(providers);
        //     var isStop = false;
        //     if (providers.Count > 0)
        //     {
        //         isStop = true;
        //         foreach (var provider in providers)
        //         {
        //             if (ReferenceEquals(sourceBinding, provider))
        //             {
        //                 isStop = false;
        //                 continue;
        //             }
        //             provider.ForwardedDataContext = dataContext;
        //         }
        //     }
        //     if (!isStop)
        //     {
        //         for (int i = 0; i < transform.childCount; i++)
        //         {
        //             transform.GetChild(i).ForwardDataContext(sourceBinding, dataContext);
        //         }
        //     }
        // }
        // finally
        // {
        //     PoolList<Binding>.Release(providers);
        // }
    }
}