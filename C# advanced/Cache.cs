using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__advanced
{
    public class Cache<TKey, TValue>
    {
        private Dictionary<TKey, (TValue Value, DateTime Expiration)> cache
            = new Dictionary<TKey, (TValue, DateTime)>();

        public void Add(TKey key, TValue value, int seconds)
        {
            cache[key] = (value, DateTime.Now.AddSeconds(seconds));
        }

        public TValue Get(TKey key)
        {
            if (cache.ContainsKey(key))
            {
                var item = cache[key];

                if (DateTime.Now < item.Expiration)
                    return item.Value;

                cache.Remove(key);
            }

            return default;
        }

        public bool Contains(TKey key)
        {
            return cache.ContainsKey(key);
        }

        public void Remove(TKey key)
        {
            cache.Remove(key);
        }
    }
}
