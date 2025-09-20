using Xunit;
using Moq;
using backend.Controllers;
using backend.Services;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class EventControllerTests
{
    private readonly Mock<EventService> _mockService;
    private readonly EventController _controller;

    public EventControllerTests()
    {
        _mockService = new Mock<EventService>(null); // null porque não usamos o ApiContext nos testes de controller
        _controller = new EventController(_mockService.Object);
    }

    private void SetUserContext(int userId)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("userId", userId.ToString())
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task GetAll_ReturnsOk_WithListOfEvents()
    {
        // Arrange
        var events = new List<Event> { new Event { Id = 1, Name = "Test", Owner = 1 } };
        _mockService.Setup(s => s.GetAllEventsAsync()).ReturnsAsync(events);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(events, okResult.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenEventExists()
    {
        var evt = new Event { Id = 1, Name = "Test", Owner = 1 };
        _mockService.Setup(s => s.GetEventByIdAsync(1)).ReturnsAsync(evt);

        var result = await _controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(evt, okResult.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenEventDoesNotExist()
    {
        _mockService.Setup(s => s.GetEventByIdAsync(1)).ReturnsAsync((Event)null);

        var result = await _controller.GetById(1);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsOk_WhenSuccessful()
    {
        var evt = new EventPostPut
        {
            Name = "New Event",
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddDays(1),
            Type = "Festival",
            LocationId = 1,
            BandLimit = 5,
            Owner = 1
        };

        var result = await _controller.Create(evt);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode ?? 200); // Garante que é 200 mesmo se for null
        _mockService.Verify(s => s.CreateEventAsync(evt), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsForbidden_IfUserNotOwner()
    {
        var evt = new Event { Id = 1, Owner = 99 };
        _mockService.Setup(s => s.GetEventByIdAsync(1)).ReturnsAsync(evt);
        SetUserContext(1);

        var result = await _controller.Update(1, new EventPostPut());

        var forbiddenResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(403, forbiddenResult.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_IfSuccessful()
    {
        var evt = new Event { Id = 1, Owner = 1 };
        var input = new EventPostPut { Name = "Updated" };
        _mockService.Setup(s => s.GetEventByIdAsync(1)).ReturnsAsync(evt);
        _mockService.Setup(s => s.UpdateEventAsync(1, 1, input)).ReturnsAsync(true);
        SetUserContext(1);

        var result = await _controller.Update(1, input);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_IfSuccessful()
    {
        var evt = new Event { Id = 1, Owner = 1 };
        _mockService.Setup(s => s.GetEventByIdAsync(1)).ReturnsAsync(evt);
        _mockService.Setup(s => s.DeleteEventAsync(1, 1)).ReturnsAsync(true);
        SetUserContext(1);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsForbidden_IfUserNotOwner()
    {
        var evt = new Event { Id = 1, Owner = 99 };
        _mockService.Setup(s => s.GetEventByIdAsync(1)).ReturnsAsync(evt);
        SetUserContext(1);

        var result = await _controller.Delete(1);

        var forbiddenResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(403, forbiddenResult.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_IfEventDoesNotExist()
    {
        _mockService.Setup(s => s.GetEventByIdAsync(1)).ReturnsAsync((Event)null);
        SetUserContext(1);

        var result = await _controller.Delete(1);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
    }
}
