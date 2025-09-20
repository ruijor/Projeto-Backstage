using Moq;
using Moq.Protected;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using backend.Controllers;
using backend.Services;
using backend.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Threading;

namespace backend.Tests
{
    public class LocationControllerTests
    {
        private readonly Mock<LocationService> _mockService;
        private readonly LocationController _controller;
        private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;

        public LocationControllerTests()
        {
            _mockService = new Mock<LocationService>(null);
            _mockHttpClientFactory = new Mock<IHttpClientFactory>();
            _controller = new LocationController(_mockService.Object, _mockHttpClientFactory.Object);
        }

        [Fact]
        public void GetAll_ReturnsOkWithLocations()
        {
            var locations = new List<Location>
            {
                new Location { ID = 1, district = "District 1", municipality = "Municipality 1", locality = "Locality 1", postcode = "4480-352", street = "Street 1" },
                new Location { ID = 2, district = "District 2", municipality = "Municipality 2", locality = "Locality 2", postcode = "4480-552", street = "Street 2" }
            };

            _mockService.Setup(s => s.GetAllLocation()).Returns(locations);

            var result = _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<Location>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public void GetById_ReturnsOkWithLocation_WhenLocationExists()
        {
            var location = new Location { ID = 1, district = "District 1", municipality = "Municipality 1", locality = "Locality 1", postcode = "4480-552", street = "Street 1" };
            _mockService.Setup(s => s.GetLocationById(1)).Returns(location);

            var result = _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Location>(okResult.Value);
            Assert.Equal(1, returnValue.ID);
        }

        [Fact]
        public void GetById_ReturnsNotFound_WhenLocationDoesNotExist()
        {
            _mockService.Setup(s => s.GetLocationById(1)).Returns((Location)null);

            var result = _controller.GetById(1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenLocationDoesNotExist()
        {
            var location = new LocationPostPut
            {
                district = "District 1",
                municipality = "Municipality 1",
                locality = "Locality 1",
                postcode = "1111",
                street = "Street 1"
            };

            _mockService.Setup(s => s.GetLocationById(1)).Returns((Location)null);

            var result = await _controller.Update(1, location);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetById_ReturnsBadRequest_WhenInvalidPostcode()
        {
            var location = new LocationPostPut
            {
                postcode = "invalid_postcode"
            };

            var result = await _controller.Add(location);

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
        }
    }
}
