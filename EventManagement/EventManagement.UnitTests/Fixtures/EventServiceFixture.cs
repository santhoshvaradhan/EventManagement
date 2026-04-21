using EventMangement.Repository.Contract;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.UnitTests.Fixtures
{
    //  Resuable setup  objects
    public class EventServiceFixture
    {

        public Mock<IEventRepository> RepoMock { get; }

        public EventServiceFixture()
        {
            RepoMock = new Mock<IEventRepository>();
        }

    }
}
