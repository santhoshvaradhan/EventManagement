using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventManagement.UnitTests.Builders;

namespace EventManagement.UnitTests.TestData
{
    // Member Data  : comes from a method or property;
    public class EventTestMemberData
    {
        public static IEnumerable<object[]> InvalidTiltes()
        {
            yield return new object[] { "" };
            yield return new object[] { "  " };
            yield return new object[] { null };
        }

        public static IEnumerable<object[]> ValidTiltes()
        {
            yield return new object[] { new CreateEventRequest().WithTitle("HelloEvent").Build() };
            yield return new object[] { new CreateEventRequest().WithTitle("WelcomeEvent").Build() };
        }

        public static IEnumerable<object[]> DuplicateTitles()
        {
            yield return new object[] { new CreateEventRequest().WithTitle("Hello").Build()};
            yield return new object[] { new CreateEventRequest().WithTitle("Welcome").Build() };
        }
    }

    // class data


}
