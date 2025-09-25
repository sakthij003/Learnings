using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StackExchange.Redis;

namespace RedisCachePOC.BAL.Helpers
{
    public class RedisConnectionFactory
    {
        //Lazy<T> ensures the object is created only once, and only when needed(lazy initialization).
        // ConnectionMultiplexer represents thread-safe connection to a Redis server.
        private static Lazy<ConnectionMultiplexer> lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
        {
            // Use "localhost:6379" for local Redis
            return ConnectionMultiplexer.Connect("localhost:6379");
        });

        public static ConnectionMultiplexer Connection => lazyConnection.Value;
    }
}
