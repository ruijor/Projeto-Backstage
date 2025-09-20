using Moq;
using Xunit;
using backend.Controllers;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using System.Collections.Generic;

namespace backend.Tests
{
    public class MessageControllerTests
    {
        private readonly Mock<MessageService> _mockMessageService;
        private readonly MessageController _controller;

        public MessageControllerTests()
        {
            _mockMessageService = new Mock<MessageService>(null);
            _controller = new MessageController(_mockMessageService.Object);
        }

        [Fact]
        public void GetAll_ReturnsOk_WhenMessagesExist()
        {
            var messages = new List<Message>
            {
                new Message { Id = 1, Content = "Hello", UserId = 1, Timestamp = DateTime.Now },
                new Message { Id = 2, Content = "Hi", UserId = 2, Timestamp = DateTime.Now }
            };

            _mockMessageService.Setup(service => service.GetAll()).Returns(messages);

            var result = _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<List<Message>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public void GetPrivate_ReturnsOk_WhenPrivateMessagesExist()
        {
            var messages = new List<Message>
            {
                new Message { Id = 1, Content = "Private Message", UserId = 1, UserRecipient = 2, Timestamp = DateTime.Now }
            };

            _mockMessageService.Setup(service => service.GetPrivateMessages(1, 2)).Returns(messages);

            var result = _controller.GetPrivate(1, 2);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<List<Message>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public void GetBandMessages_ReturnsOk_WhenMessagesExist()
        {
            var messages = new List<Message>
            {
                new Message { Id = 1, Content = "Band Message", UserId = 1, BandId = 1, Timestamp = DateTime.Now }
            };

            _mockMessageService.Setup(service => service.GetBandMessages(1)).Returns(messages);

            var result = _controller.GetBandMessages(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<List<Message>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public void Send_ReturnsOk_WhenMessageIsSentSuccessfully()
        {
            var message = new MessagePostPut
            {
                UserId = 1,
                Content = "New Message"
            };

            _mockMessageService.Setup(service => service.SendMessage(It.IsAny<MessagePostPut>()));

            var result = _controller.Send(message);

            // Validar o código HTTP e o corpo da resposta
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode); 
        }


        [Fact]
        public void Send_ReturnsBadRequest_WhenMessageIsInvalid()
        {
            var message = new MessagePostPut
            {
                UserId = 1,
                Content = string.Empty // Content is required, so this should be invalid
            };

            _controller.ModelState.AddModelError("Content", "Required");

            var result = _controller.Send(message);

            // Validar o código HTTP e o corpo da resposta
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);  // Verifica o código HTTP
            var response = badRequestResult.Value as SerializableError;
            Assert.NotNull(response);
        }

        [Fact]
        public void Delete_ReturnsOk_WhenMessageIsDeletedSuccessfully()
        {
            _mockMessageService.Setup(service => service.Delete(It.IsAny<int>()));

            var result = _controller.Delete(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);  // Verifica o código HTTP
        }
    }
}
