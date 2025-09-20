using Xunit;
using Moq;
using backend.Controllers;
using backend.Services;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

public class EventParticipantControllerTests
{
    private readonly Mock<EventParticipantService> _mockService;
    private readonly EventParticipantController _controller;

    public EventParticipantControllerTests()
    {
        _mockService = new Mock<EventParticipantService>(null);
        _controller = new EventParticipantController(_mockService.Object);
    }

    [Fact]
    public void GetAll_ReturnsOkWithParticipants()
    {
        var participants = new List<EventParticipant>
        {
            new EventParticipant { EventId = 1, EntityId = 10, EntityType = "band", Accepted = true }
        };
        _mockService.Setup(s => s.GetAll()).Returns(participants);

        var result = _controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(participants, okResult.Value);
    }

    [Fact]
    public void GetSpecificParticipant_ReturnsOk()
    {
        var participant = new EventParticipant { EventId = 1, EntityId = 10, EntityType = "band", Accepted = true };
        _mockService.Setup(s => s.GetSpecificParticipant(1, 10, "band")).Returns(participant);

        var result = _controller.GetSpecificParticipant(1, 10, "band");

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(participant, okResult.Value);
    }

    [Fact]
    public void GetParticipants_ReturnsOk()
    {
        var participants = new List<EventParticipant>();
        _mockService.Setup(s => s.GetParticipantsByEventId(1)).Returns(participants);

        var result = _controller.GetParticipants(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(participants, okResult.Value);
    }

    [Fact]
    public void GetEventsByEntity_ReturnsOk()
    {
        var events = new List<EventParticipant>();
        _mockService.Setup(s => s.GetEventsParticipedByEntity(10, "band")).Returns(events);

        var result = _controller.GetEventsByEntity(10, "band");

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(events, okResult.Value);
    }

    [Fact]
    public async Task AddParticipant_ReturnsOk()
    {
        // Arrange
        var ep = new EventParticipant
        {
            EventId = 1,
            EntityId = 1,
            EntityType = "User",
            Accepted = false
        };

        // Act
        var result =  _controller.AddParticipant(ep);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);  // Verifica se o código de status HTTP é 200
        _mockService.Verify(s => s.AddParticipant(It.IsAny<EventParticipant>()), Times.Once);
    }


    [Fact]
    public void UpdateParticipant_ReturnsNotFound_IfNotExist()
    {
        _mockService.Setup(s => s.GetSpecificParticipant(1, 10, "band")).Returns((EventParticipant)null);

        var result = _controller.UpdateParticipant(1, 10, "band", new EventParticipant());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateParticipant_ReturnsOk_IfSuccessful()
    {
        // Arrange
        var ep = new EventParticipant { Accepted = true };
        var eventId = 1;
        var entityId = 1;
        var entityType = "User";

        _mockService.Setup(s => s.GetSpecificParticipant(eventId, entityId, entityType))
            .Returns(new EventParticipant { EventId = eventId, EntityId = entityId, EntityType = entityType });

        // Act
        var result =  _controller.UpdateParticipant(eventId, entityId, entityType, ep);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);  // Verifica se o código de status HTTP é 200
        _mockService.Verify(s => s.UpdateParticipantAccStatus(eventId, entityId, entityType, ep), Times.Once);
    }


    [Fact]
    public void RemoveParticipant_ReturnsNoContent_IfSuccessful()
    {
        _mockService.Setup(s => s.RemoveParticipant(1, 10, "band")).Returns(true);

        var result = _controller.RemoveParticipant(1, 10, "band");

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void RemoveParticipant_ReturnsNotFound_IfNotFound()
    {
        _mockService.Setup(s => s.RemoveParticipant(1, 10, "band")).Returns(false);

        var result = _controller.RemoveParticipant(1, 10, "band");

        Assert.IsType<NotFoundResult>(result);
    }
}
