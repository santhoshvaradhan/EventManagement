using EventManagement.Entities;
using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventManagement.UnitTests.Builders;

namespace EventManagement.UnitTests.TestData 


{
    public class EventValidationData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { new CreateEventRequest().WithTitle("Hello").WithLocation("Chennai").WithMaxParticipants(20).Build(),"hello" };

            yield return new object[] { new CreateEventRequest().WithTitle("Welcome").Build(),"WELCOME" };
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
 