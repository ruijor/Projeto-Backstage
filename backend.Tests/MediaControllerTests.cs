using Moq;
using Xunit;
using backend.Controllers;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace backend.Tests
{
    public class MediaControllerTests
    {
        private readonly Mock<MediaService> _mockMediaService;
        private readonly MediaController _controller;

        public MediaControllerTests()
        {
            _mockMediaService = new Mock<MediaService>(null);
            _controller = new MediaController(_mockMediaService.Object);
        }

        [Fact]
        public async Task UploadMedia_ReturnsOk_WhenFileIsUploadedSuccessfully()
        {
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(_ => _.FileName).Returns("test.jpg");
            mockFile.Setup(_ => _.Length).Returns(1000);

            var mediaUpload = new MediaUpload
            {
                EntityId = 1,
                EntityType = "entityType",
                MediaType = "image",
                File = mockFile.Object
            };

            _mockMediaService.Setup(service => service.AddMediaAsync(It.IsAny<MediaUpload>())).Returns(Task.CompletedTask);

            var result = await _controller.UploadMedia(mediaUpload);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = okResult.Value;
            Assert.Contains("message", response.ToString());
        }

        [Fact]
        public async Task UploadMedia_ReturnsBadRequest_WhenFileTypeIsNotAllowed()
        {
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(_ => _.FileName).Returns("test.exe");
            mockFile.Setup(_ => _.Length).Returns(1000);

            var mediaUpload = new MediaUpload
            {
                EntityId = 1,
                EntityType = "entityType",
                MediaType = "exe",
                File = mockFile.Object
            };

            var result = await _controller.UploadMedia(mediaUpload);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = badRequestResult.Value;
            Assert.Contains("message", response.ToString());
        }

        [Fact]
        public async Task UpdateMedia_ReturnsOk_WhenMediaIsUpdatedSuccessfully()
        {
            var mediaUpdate = new MediaUpdate
            {
                MediaType = "image",
                File = new Mock<IFormFile>().Object
            };

            _mockMediaService.Setup(service => service.UpdateMediaAsync(It.IsAny<int>(), It.IsAny<MediaUpdate>())).ReturnsAsync(true);

            var result = await _controller.UpdateMedia(1, mediaUpdate);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = okResult.Value;
            Assert.Contains("message", response.ToString());
        }

        [Fact]
        public async Task UpdateMedia_ReturnsNotFound_WhenMediaToUpdateDoesNotExist()
        {
            var mediaUpdate = new MediaUpdate
            {
                MediaType = "image",
                File = new Mock<IFormFile>().Object
            };

            _mockMediaService.Setup(service => service.UpdateMediaAsync(It.IsAny<int>(), It.IsAny<MediaUpdate>())).ReturnsAsync(false);

            var result = await _controller.UpdateMedia(1, mediaUpdate);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteMedia_ReturnsNoContent_WhenMediaIsDeletedSuccessfully()
        {
            _mockMediaService.Setup(service => service.DeleteMediaAsync(It.IsAny<int>())).ReturnsAsync(true);

            var result = await _controller.DeleteMedia(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteMedia_ReturnsNotFound_WhenMediaToDeleteDoesNotExist()
        {
            _mockMediaService.Setup(service => service.DeleteMediaAsync(It.IsAny<int>())).ReturnsAsync(false);

            var result = await _controller.DeleteMedia(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetMediaUrl_ReturnsNotFound_WhenMediaDoesNotExist()
        {
            _mockMediaService.Setup(service => service.GetMediaByIdAsync(It.IsAny<int>())).ReturnsAsync((Media)null);

            var result = await _controller.GetMediaUrl(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetAllMedia_ReturnsOk_WhenMediaListIsRetrievedSuccessfully()
        {
            var mediaList = new List<Media>
            {
                new Media { Id = 1, Name = "test1.jpg", MediaType = "image", EntityId = 1, EntityType = "entityType" },
                new Media { Id = 2, Name = "test2.mp4", MediaType = "video", EntityId = 1, EntityType = "entityType" }
            };

            _mockMediaService.Setup(service => service.GetAllMediaAsync(It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(mediaList);

            var result = await _controller.GetAllMedia(1, "entityType");

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode ?? 200);
        }
    }
}
