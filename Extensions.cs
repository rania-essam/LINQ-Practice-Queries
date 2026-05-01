using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace linq2
{
    public static class Extensions
    {

        // What is Predicate ?? -- is A Function that Takes one parameter and returns a bool 
        public static IEnumerable<T> Filter<T>(this IEnumerable<T> list , Predicate<T> Predict )
        {

            foreach (var item in list)
            {
                if (Predict(item))
                    yield return item;
            }
        }

        // want to create extension function that takes list of objects And Returns Only One Attribute of each object in the list

        // What is Func ?? -- is A Function that Takes one parameter and returns a value of

        public static IEnumerable<TResult> Choose<TSource, TResult>(this IEnumerable<TSource> list, Func<TSource, TResult> select)
        {
            foreach(var item in list)
            {
                yield return select(item);
            }
        }


    }
}
