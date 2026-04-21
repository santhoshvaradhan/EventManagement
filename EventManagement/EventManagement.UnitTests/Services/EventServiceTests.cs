using EventManagement.Entities;
using EventManagement.Services.Concrete;
using EventManagement.Services.Dtos;
using EventManagement.UnitTests.Fixtures;
using EventMangement.Repository.Contract;
using Moq;
using EventManagement.UnitTests.Builders;
using EventManagement.UnitTests.TestData;

namespace EventManagement.UnitTests.Services
{

    [Collection("EventServiceCollection")]
    public class CreateEventTests
    {
        private readonly Mock<IEventRepository> _eventRepositoryMock;

        private readonly EventService _eventService;

        public CreateEventTests()
        {
            _eventRepositoryMock = new Mock<IEventRepository>();
            _eventService = new EventService(_eventRepositoryMock.Object);
        }

        [Fact] // Fact is Attribute which say that method excuting for one time: 
        // One scenario , no inputs , simple test
        public async Task CreateEventAsync_Should_Call_AddAsync_Once()
        {
            // Arrange
            var dto = new CreateEventDto
            {
                Title = "Title",
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddDays(2),
                Description = "Description",
                MaxParticipants = 200,
                Location = "Chennai"
            };

            _eventRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await _eventService.CreateEventAsync(dto, CancellationToken.None);

            // Assert
            Assert.True(result);
            _eventRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [MemberData(nameof(EventTestMemberData.InvalidTiltes), MemberType = typeof(EventTestMemberData))]
        public async Task CreateEventAsync_ShouldThrowException_When_InvalidTitle(string title)
        {
            // Arrange
            var dto = new CreateEventDto
            {
                Title = title,
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddDays(2),
                Description = "Description",
                MaxParticipants = 200,
                Location = "Chennai"
            };

            _eventRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var ex = await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                await _eventService.CreateEventAsync(dto, CancellationToken.None);
            });

            Assert.NotNull(ex);
            Assert.IsType<ArgumentNullException>(ex);
            Assert.Equal("title is should not be null value", ex.ParamName);
        }

        [Theory]
        [MemberData(nameof(EventTestMemberData.ValidTiltes), MemberType = typeof(EventTestMemberData))]
        public async Task CreateEventAsync_ValidTitle_ShouldPass(CreateEventDto dto)
        {
            _eventRepositoryMock.Setup(r => r.ExistByTitleAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            _eventRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            Assert.True(await _eventService.CreateEventAsync(dto,CancellationToken.None));
        }

        [Fact]
        public async Task CreateEventAsync_Event_EndTime_LesserThan_StartTime_ShouldThrowException()
        {
            // Arrange
            var dto = new CreateEventDto
            {
                Title = "hello",
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddDays(-2),
                Description = "Description",
                MaxParticipants = 200,
                Location = "Chennai"
            };

            _eventRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            var result = await Record.ExceptionAsync(async () =>
            {
                await _eventService.CreateEventAsync(dto, CancellationToken.None);
            });

            Assert.NotNull(result);
            Assert.IsType<Exception>(result);
            Assert.Equal("starting time of event should less than ending time of event", result.Message);
        }

        [Theory]
        [ClassData(typeof(EventValidationData))]
        public async Task CreateEventAsync_Event_Duplicate_EventTitle_ShouldThrowException(CreateEventDto dto,string title)
        { 

            _eventRepositoryMock.Setup(r => r.ExistByTitleAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(() => string.Equals(title,dto.Title,StringComparison.OrdinalIgnoreCase));

            var result = await Record.ExceptionAsync(async () =>
            {
                await _eventService.CreateEventAsync(dto, CancellationToken.None);
            });
            Assert.NotNull(result);
            Assert.IsType<Exception>(result);
            Assert.Equal("title is already exist in database, try another name.", result.Message);
            _eventRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }

    [Collection("EventServiceCollection")]
    public class GetAllEventTests
    {
        private readonly EventServiceFixture _eventServiceFixture;

        private readonly EventService _eventService;

        public GetAllEventTests( EventServiceFixture eventServiceFixture)
        {
            _eventServiceFixture = eventServiceFixture;
            _eventService = new EventService(eventServiceFixture.RepoMock.Object);
        }

        [Fact]
        public async Task GetAllEventAsync_Should_Call_GetAllAsync_Once()
        {
          var _repoMock = _eventServiceFixture.RepoMock;
            var list = new List<Event>
          {
              new Event { Id = Guid.NewGuid(),Title = "A",},
              new Event { Id = Guid.NewGuid(), Title = "B",},
              new Event { Id = Guid.NewGuid(), Title= "C",}
          };
          _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(list);
          var result = await  _eventService.GetAllEventAsync(It.IsAny<CancellationToken>());
          Assert.Equal(3,result.Count());
          Assert.Single(result,list.FirstOrDefault());
          Assert.Equal(list, result);
          _repoMock.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllEventAsync_WhenNoRecords_ReturnEmptyList()
        {
            _eventServiceFixture.RepoMock.Setup(r => r.GetAllAsync(CancellationToken.None)).ReturnsAsync(new List<Event>());

            var result = await _eventService.GetAllEventAsync(CancellationToken.None);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllEventAsync_WhenRepository_ThrowException()
        {
            _eventServiceFixture.RepoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new System.Exception("DB Error"));

            //var ex = await _eventService.GetAllEventAsync(CancellationToken.None);
            var ex = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await _eventService.GetAllEventAsync(CancellationToken.None);
            });
            Assert.NotNull(ex);
            Assert.IsType<Exception>(ex);
            Assert.Equal("DB Error", ex.Message);



        }
    }

    [Collection("EventServiceCollection")]
    public class GetEventByIdTests
    {
        private readonly EventServiceFixture _eventServiceFixture;
        private readonly EventService _eventService;

      
        public GetEventByIdTests(EventServiceFixture eventServiceFixture)
        {
            _eventServiceFixture = eventServiceFixture;
            _eventService = new EventService(_eventServiceFixture.RepoMock.Object);
        }

        [Fact]
        public async Task GetEventById_GetExistEvent_Should_Call_GetByIdAsync_Once()
        {
            var _repMock = _eventServiceFixture.RepoMock;

            Guid Id = Guid.NewGuid();
            Event EventObj = new EventBuilder().WithId(Id).WithName("Title").WithIsActive(true).Build();
            //Event EventObj = new Event()
            //{
            //    Id = Id,
            //    Title = "Title",
            //    IsActive = true,
            //};
            _repMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(),It.IsAny<CancellationToken>())).ReturnsAsync(EventObj);

            var result = await _eventService.GetEventByIdAsync(Id,CancellationToken.None);
            Assert.NotNull(result);
            Assert.IsType<Event>(result);
            Assert.Equal(Id, result.Id);
            Assert.Equal("Title", result.Title);
            _repMock.Verify(r=>r.GetByIdAsync(It.IsAny<Guid>(),It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetEventById_NotExistEvent_Should_ThrowException()
        {
            var _repMock = _eventServiceFixture.RepoMock;

            _repMock.Invocations.Clear();

            _repMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);

            var ex = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await _eventService.GetEventByIdAsync(Guid.NewGuid(), CancellationToken.None);
             });
            Assert.NotNull(ex);
            Assert.IsType<Exception>(ex);
            Assert.Equal("Event not found",ex.Message);
            _repMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(),It.IsAny<CancellationToken>()),Times.Once);
        }

    }

    [Collection("EventServiceCollection")]
    public class DeleteEventTests
    {
        private readonly Mock<IEventRepository> _eventRepositoryMock;
        private readonly EventService _service;
        public DeleteEventTests() 
        {
            _eventRepositoryMock = new Mock<IEventRepository>();
            _service = new EventService(_eventRepositoryMock.Object);
        }

        [Fact]
        public async Task DeleteEvent_ExistEvent_Should_Call_DeleteAsync_Once()
        {
            // Arrange
            Guid id = Guid.NewGuid();
            var EventObject = new EventBuilder().WithId(id).Build();

            _eventRepositoryMock.Setup(r => r.DeleteAsync(It.Is<Guid>(g=>g==id && g!=Guid.Empty),It.IsAny<CancellationToken>())).ReturnsAsync(true);

            _eventRepositoryMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(EventObject);

            // Act - method calls or trigger like setup
            var Result = await _service.DeleteEventAsync(id,CancellationToken.None);

            // Assert - Verify
            _eventRepositoryMock.Verify(r => r.DeleteAsync(id,It.IsAny<CancellationToken>()), Times.Once);

            _eventRepositoryMock.Verify(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);

            Assert.True(Result);
        }

        [Fact]
        public async Task DeleteEvent_NotExistEvent_Should_NotCall_DeleteAsync()
        {
            // Arrange
            Guid id = Guid.NewGuid();
            var EventObject = new EventBuilder().WithId(id).Build();

            // Act - method calls or trigger like setup
            //_eventRepositoryMock.Setup(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            _eventRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Event?) null);
            // Assert - Verify
            var ex = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await _service.DeleteEventAsync(id, CancellationToken.None);
            });

            _eventRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            _eventRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.NotNull(ex);
            Assert.IsType<Exception>(ex);
            Assert.Equal("event doesn't exist", ex.Message);

        }

        [Fact]
        public async Task DeleteEvent_ExistEvent_CannotDelete_StartedEvent_Should_NotCall_DeleteAsync()
        {
            Guid Id = Guid.NewGuid();
            var EventObject = new EventBuilder().WithId(Id).WithCreateDate(new DateTime(2026,02,28)).WithStartTime(new DateTime(2026,03,01)).WithEndTime(new DateTime(26,03,02)).Build();

            _eventRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(EventObject);
            // Assert - Verify
            var ex = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await _service.DeleteEventAsync(Id, CancellationToken.None);
            });

            _eventRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            _eventRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.NotNull(ex);
            Assert.IsType<Exception>(ex);
            Assert.Equal("can't able to delete started event", ex.Message);
        }

        [Fact]
        public async Task DeleteEvent_ExistEvent_InvalidTimeDifference_StartedEvent_Should_NotCall_DeleteAsync()
        {
            Guid Id = Guid.NewGuid();
            var EventObject = new EventBuilder().WithId(Id).WithCreateDate(new DateTime(2026, 02, 28)).WithStartTime(new DateTime(2026, 03, 02,20,35,50)).WithEndTime(new DateTime(26, 03, 02)).Build();

            _eventRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(EventObject);
            // Assert - Verify
            var ex = await Assert.ThrowsAsync<Exception>(async () =>
            {
                await _service.DeleteEventAsync(Id, CancellationToken.None);
            });

            _eventRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            _eventRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.NotNull(ex);
            Assert.IsType<Exception>(ex);
            Assert.Equal("can't able to delete started event", ex.Message);
        }
    }

    [Collection("EventServiceCollection")]
    public class UpdateEventTests
    {
        private readonly EventService _service;
        private readonly Mock<IEventRepository> _eventRepositoryMock;
        public UpdateEventTests()
        {
            _eventRepositoryMock = new Mock<IEventRepository>();
            _service = new EventService(_eventRepositoryMock.Object);
        }

        [Fact]
        public async Task UpdateEvent_ExistEvent_ValidateEvent_Should_Call_UpdateAsync_Once()
        {
            // Arrange

            Guid Id = Guid.NewGuid();
            Event @event = new EventBuilder().WithId(Id).WithName("Hello").Build();

            IEvent? UpdateEvent = null;

            // Act
            _eventRepositoryMock.Setup(r => r.GetByIdAsync(It.Is<Guid>(id => id==Id), It.IsAny<CancellationToken>())).ReturnsAsync(@event);
            _eventRepositoryMock.Setup(r => r.ExistByTitleAsync(It.Is<string>(title => title == @event.Title), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            _eventRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>())).Callback(( IEvent @event, CancellationToken ct) => { UpdateEvent = @event; }).ReturnsAsync(true);
             

            // Assert
            Assert.True(await _service.UpdateEventAsync(Id, @event,It.IsAny<CancellationToken>()));
            _eventRepositoryMock.Verify(r => r.GetByIdAsync(It.Is<Guid>(r => r == Id),It.IsAny<CancellationToken>()),Times.Once);
            _eventRepositoryMock.Verify(r => r.ExistByTitleAsync(It.Is<string>(r => r == @event.Title), It.IsAny<CancellationToken>()),Times.Once);
            _eventRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Event>(r => r.Id == @event.Id && r.Title == @event.Title && r.CreateDate == @event.CreateDate), It.IsAny<CancellationToken>()), Times.Once);
            
        }

        [Fact]

        public async Task UpdatEvent_InValidateEvent_DuplicateTitle_ShouldNotCall_UpdateAsync()
        {
            // Arrange
            Guid Id = Guid.NewGuid();
            Event @event = new EventBuilder().WithId(Id).WithName("Hello").Build();

            IEvent? UpdateEvent = null;

            // Act
            _eventRepositoryMock.Setup(r => r.GetByIdAsync(It.Is<Guid>(id => id == Id), It.IsAny<CancellationToken>())).ReturnsAsync(@event);
            _eventRepositoryMock.Setup(r => r.ExistByTitleAsync(It.Is<string>(title => title == @event.Title), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var result = await Record.ExceptionAsync(async () =>
            {
                await _service.UpdateEventAsync(Id, @event, CancellationToken.None);
            });
            Assert.NotNull(result);
            Assert.Equal("event title already exist", result.Message);
            _eventRepositoryMock.Verify(r => r.GetByIdAsync(It.Is<Guid>(r => r == Id), It.IsAny<CancellationToken>()), Times.Once);
            _eventRepositoryMock.Verify(r => r.ExistByTitleAsync(It.Is<string>(r => r == @event.Title), It.IsAny<CancellationToken>()), Times.Once);
            _eventRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);



        }
        [Fact]
        public async Task UpdatEvent_EventNotExist_ShouldNotCall_ExistByTitleAsync_And_UpdateAsync()
        {
            // Arrange
            Guid Id = Guid.NewGuid();
            Event @event = new EventBuilder().WithId(Id).WithName("Hello").Build();

            IEvent? UpdateEvent = null;

            // Act
            _eventRepositoryMock.Setup(r => r.GetByIdAsync(It.Is<Guid>(id => id == Id), It.IsAny<CancellationToken>())).ReturnsAsync((Event?) null);
           // _eventRepositoryMock.Setup(r => r.ExistByTitleAsync(It.Is<string>(title => title == @event.Title), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var result = await Record.ExceptionAsync(async () =>
            {
                await _service.UpdateEventAsync(Id, @event, CancellationToken.None);
            });
            Assert.NotNull(result);
            Assert.Equal("event doesn't exist", result.Message);
            _eventRepositoryMock.Verify(r => r.GetByIdAsync(It.Is<Guid>(r => r == Id), It.IsAny<CancellationToken>()), Times.Once);
            _eventRepositoryMock.Verify(r => r.ExistByTitleAsync(It.Is<string>(r => r == @event.Title), It.IsAny<CancellationToken>()), Times.Never);
            _eventRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);

        }
       
        [Theory] // This Theory attribute say this excuting for different test cases for different or multiple times but method wrote for once
        // same logic
        //different inputs
        // validation cases
        //edge cases
        [InlineData("")] //  inlineData suppprt for primitive data types not for objet types like objects, complex class, new list<>, new event()
        [InlineData("  ")] // support type int ,string,bool,double, enum , null.
        [InlineData(null)]
        public async Task UpdatEvent_ShouldThrowException_WhenTitleIsEmptyOrNull(string? titile)
        {
            // Arrange
            Guid Id = Guid.NewGuid();
            Event @event = new EventBuilder().WithId(Id).WithName(titile).Build();

            // Act
            _eventRepositoryMock.Setup(r => r.GetByIdAsync(It.Is<Guid>(id => id == Id), It.IsAny<CancellationToken>())).ReturnsAsync(@event);
            // _eventRepositoryMock.Setup(r => r.ExistByTitleAsync(It.Is<string>(title => title == @event.Title), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var result = await Record.ExceptionAsync(async () =>
            {
                await _service.UpdateEventAsync(Id, @event, CancellationToken.None);
            });

            Assert.NotNull(result);

            //Assert.Equal("EventManagement.Services", result.Source); // project name or soure which error raise.
            //Assert.Equal("title is should not be null value",result.ParamName);

            Assert.IsType<ArgumentNullException>(result);
           
            //_eventRepositoryMock.Verify(r => r.GetByIdAsync(It.Is<Guid>(r => r == Id), It.IsAny<CancellationToken>()), Times.Once);
            //_eventRepositoryMock.Verify(r => r.ExistByTitleAsync(It.Is<string>(r => r == @event.Title), It.IsAny<CancellationToken>()), Times.Never);
            //_eventRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);

        }
    }
}
   