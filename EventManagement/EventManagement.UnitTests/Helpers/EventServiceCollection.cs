using EventManagement.UnitTests.Fixtures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.UnitTests.Helpers
{
    // group related tests classes

    [CollectionDefinition("EventServiceCollection")] 
    public class EventServiceCollection : ICollectionFixture<EventServiceFixture>
    {
        // No code required — just a marker
    }

}
