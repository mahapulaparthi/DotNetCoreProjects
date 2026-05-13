using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using CMD.Clinics.Business.Services.Clinics;
using CMD.Clinics.API.Services.Controllers.Clinics;
using CMD.Clinics.API.DTOs.Clinics;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMD.Clinics.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using CMD.Clinics.Business.Services.Exceptions;

namespace CMD.Clinics.Tests.Controllers
{
    [TestClass]
    public class ClinicControllerTests
    {
        private Mock<IClinicService> _clinicServiceMock;
        private ClinicController _clinicController;

        [TestInitialize]
        public void TestInitialize()
        {
            // Initialize mocks and the controller
            _clinicServiceMock = new Mock<IClinicService>();
            _clinicController = new ClinicController(_clinicServiceMock.Object);
        }

        /*  //positive testcase
          [TestMethod]
          public async Task AddClinic_ValidClinicDto_ReturnsCreatedResult()
          {
              // Arrange
              var validClinicDto = new ClinicDto { Name = "Test Clinic", Branch = "Main Branch" };
              _clinicServiceMock.Setup(s => s.AddClinic(It.IsAny<ClinicDto>()))
                  .Returns(new ClinicResponse { ClinicCode = "CMDCL1001" });

              // Act
              var result = await _clinicController.AddClinic(validClinicDto);

              // Assert
              Assert.IsInstanceOfType(result, typeof(CreatedResult));
              var createdResult = result as CreatedResult;
              Assert.IsNotNull(createdResult.Value);
              Assert.AreEqual("CMDCL1001", (createdResult.Value as ClinicResponse)?.ClinicCode);
          }

          //Negative Testcase
          [TestMethod]
          public async Task AddClinic_InvalidModelState_ReturnsBadRequest()
          {
              // Arrange
              _clinicController.ModelState.AddModelError("Name", "Name is required.");
              var invalidClinicDto = new ClinicDto { Branch = "Main Branch" };

              // Act
              var result = await _clinicController.AddClinic(invalidClinicDto);

              // Assert
              Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
          }

          //Edge case
          [TestMethod]
          public async Task AddClinic_ServiceFails_ReturnsBadRequest()
          {
              // Arrange
              var validClinicDto = new ClinicDto { Name = "Test Clinic", Branch = "Main Branch" };
              _clinicServiceMock.Setup(s => s.AddClinic(It.IsAny<ClinicDto>()))
                  .Returns((ClinicResponse)null);

              // Act
              var result = await _clinicController.AddClinic(validClinicDto);

              // Assert
              Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
          }

          //EdgeCase
          [TestMethod]
          public async Task AddClinic_ExceptionThrown_ReturnsInternalServerError()
          {
              // Arrange
              var clinicDto = new ClinicDto { Name = "Test Clinic", Branch = "Main Branch" };
              _clinicServiceMock.Setup(s => s.AddClinic(It.IsAny<ClinicDto>()))
                  .Throws(new Exception("Database error"));

              // Act
              var result = await _clinicController.AddClinic(clinicDto);

              // Assert
              Assert.IsInstanceOfType(result, typeof(ObjectResult));
              var objectResult = result as ObjectResult;
              Assert.AreEqual(500, objectResult.StatusCode);
              Assert.AreEqual("Database error", objectResult.Value);
          }


          //positive case
          [TestMethod]
          public async Task GetAllClinics_ValidRequest_ReturnsPaginatedClinics()
          {
              // Arrange
              _clinicServiceMock.Setup(s => s.GetAllClinics(It.IsAny<int>(), It.IsAny<int>()))
                  .Returns(new List<ClinicResponse> { new ClinicResponse { Name = "Clinic 1" } });

              // Act
              var result = await _clinicController.GetAllClinics(1, 10);

              // Assert
              Assert.IsInstanceOfType(result, typeof(CreatedResult));
              var createdResult = result as CreatedResult;
              Assert.IsNotNull(createdResult.Value);
              Assert.AreEqual(1, (createdResult.Value as List<ClinicResponse>).Count);
          }

          //Negative case
          [TestMethod]
          public async Task GetAllClinics_InvalidPageNumber_ReturnsBadRequest()
          {
              // Arrange
              var invalidPageNumber = 0;

              // Act
              var result = await _clinicController.GetAllClinics(invalidPageNumber, 10);

              // Assert
              Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
              var badRequestResult = result as BadRequestObjectResult;
              Assert.AreEqual("Page number and page size must be greater than 0.", badRequestResult.Value);
          }

          //Edge case
          [TestMethod]
          public async Task GetAllClinics_NoClinicsFound_ReturnsEmptyList()
          {
              // Arrange
              _clinicServiceMock.Setup(s => s.GetAllClinics(It.IsAny<int>(), It.IsAny<int>()))
                  .Returns(new List<ClinicResponse>());

              // Act
              var result = await _clinicController.GetAllClinics(1, 10);

              // Assert
              Assert.IsInstanceOfType(result, typeof(CreatedResult));
              var createdResult = result as CreatedResult;
              Assert.AreEqual(0, (createdResult.Value as List<ClinicResponse>).Count);
          }

          //Edge case
          [TestMethod]
          public async Task GetAllClinics_LargePageSize_ReturnsLimitedClinics()
          {
              // Arrange
              var clinics = Enumerable.Range(1, 100)
                  .Select(i => new ClinicResponse { Name = $"Clinic {i}" }).ToList();
              _clinicServiceMock.Setup(s => s.GetAllClinics(It.IsAny<int>(), It.IsAny<int>()))
                  .Returns(clinics);

              // Act
              var result = await _clinicController.GetAllClinics(1, 100);

              // Assert
              Assert.IsInstanceOfType(result, typeof(CreatedResult));
              var createdResult = result as CreatedResult;
              Assert.AreEqual(100, (createdResult.Value as List<ClinicResponse>).Count);
              Assert.AreEqual("Clinic 1", ((List<ClinicResponse>)createdResult.Value)[0].Name);
          }
        */
        // Positive Test Case: Add a clinic with valid inputs and check if the response is CreatedResult
        [TestMethod]
        public async Task AddClinic_ValidClinicDto_ReturnsCreatedResult()
        {
            // Arrange
            var validClinicDto = new ClinicDto { Name = "Test Clinic", Branch = "Main Branch" };
            _clinicServiceMock.Setup(s => s.AddClinic(It.IsAny<ClinicDto>()))
                .Returns(new ClinicResponse { ClinicCode = "CMDCL1001" });

            // Act
            var result = await _clinicController.AddClinic(validClinicDto);

            // Assert
            Assert.IsInstanceOfType(result, typeof(CreatedResult)); // Verifies that the result is Created
            var createdResult = result as CreatedResult;
            Assert.IsNotNull(createdResult.Value);
            Assert.AreEqual("CMDCL1001", (createdResult.Value as ClinicResponse)?.ClinicCode); // Verifies the clinic code
        }

        // Negative Test Case: Add a clinic when the model state is invalid
        [TestMethod]
        public async Task AddClinic_InvalidModelState_ReturnsBadRequest()
        {
            // Arrange
            _clinicController.ModelState.AddModelError("Name", "Name is required.");
            var invalidClinicDto = new ClinicDto { Branch = "Main Branch" };

            // Act
            var result = await _clinicController.AddClinic(invalidClinicDto);

            // Assert
            Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult)); // Verifies a BadRequest response
        }

        // Edge Case: Add clinic service fails, return BadRequest
        [TestMethod]
        public async Task AddClinic_ServiceFails_ReturnsBadRequest()
        {
            // Arrange
            var validClinicDto = new ClinicDto { Name = "Test Clinic", Branch = "Main Branch" };
            _clinicServiceMock.Setup(s => s.AddClinic(It.IsAny<ClinicDto>())).Returns((ClinicResponse)null);

            // Act
            var result = await _clinicController.AddClinic(validClinicDto);

            // Assert
            Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult)); // Verifies BadRequest if service fails
        }

        // Edge Case: Exception is thrown during clinic addition, return InternalServerError
        [TestMethod]
        public async Task AddClinic_ExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            var clinicDto = new ClinicDto { Name = "Test Clinic", Branch = "Main Branch" };
            _clinicServiceMock.Setup(s => s.AddClinic(It.IsAny<ClinicDto>()))
                .Throws(new Exception("Database error"));

            // Act
            var result = await _clinicController.AddClinic(clinicDto);

            // Assert
            Assert.IsInstanceOfType(result, typeof(ObjectResult)); // Verifies that the response is ObjectResult
            var objectResult = result as ObjectResult;
            Assert.AreEqual(500, objectResult.StatusCode); // Verifies the status code is 500 for InternalServerError
            Assert.AreEqual("Database error", objectResult.Value); // Verifies the error message
        }

        // Positive Test Case: Get all clinics and verify if they are paginated correctly
        [TestMethod]
        public async Task GetAllClinics_ValidRequest_ReturnsPaginatedClinics()
        {
            // Arrange
            _clinicServiceMock.Setup(s => s.GetAllClinics(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(new List<ClinicResponse> { new ClinicResponse { Name = "Clinic 1" } });

            // Act
            var result = await _clinicController.GetAllClinics(1, 10);

            // Assert
            Assert.IsInstanceOfType(result, typeof(CreatedResult)); // Verifies that the result is Created
            var createdResult = result as CreatedResult;
            Assert.IsNotNull(createdResult.Value); // Verifies clinics are returned
            Assert.AreEqual(1, (createdResult.Value as List<ClinicResponse>).Count); // Verifies correct number of clinics are returned
        }

        // Negative Test Case: Invalid page number provided, returns BadRequest
        [TestMethod]
        public async Task GetAllClinics_InvalidPageNumber_ReturnsBadRequest()
        {
            // Arrange
            var invalidPageNumber = 0;

            // Act
            var result = await _clinicController.GetAllClinics(invalidPageNumber, 10);

            // Assert
            Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult)); // Verifies BadRequest response
            var badRequestResult = result as BadRequestObjectResult;
            Assert.AreEqual("Page number and page size must be greater than 0.", badRequestResult.Value); // Verifies the error message
        }

        // Edge Case: No clinics found in the database, returns an empty list
        [TestMethod]
        public async Task GetAllClinics_NoClinicsFound_ReturnsEmptyList()
        {
            // Arrange
            _clinicServiceMock.Setup(s => s.GetAllClinics(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(new List<ClinicResponse>());

            // Act
            var result = await _clinicController.GetAllClinics(1, 10);

            // Assert
            Assert.IsInstanceOfType(result, typeof(CreatedResult)); // Verifies that the result is Created
            var createdResult = result as CreatedResult;
            Assert.AreEqual(0, (createdResult.Value as List<ClinicResponse>).Count); // Verifies that no clinics are returned
        }

        // Edge Case: Test with a large number of clinics, verifying limited results returned based on page size
        [TestMethod]
        public async Task GetAllClinics_LargePageSize_ReturnsLimitedClinics()
        {
            // Arrange
            var clinics = Enumerable.Range(1, 100)
                .Select(i => new ClinicResponse { Name = $"Clinic {i}" }).ToList();
            _clinicServiceMock.Setup(s => s.GetAllClinics(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(clinics);

            // Act
            var result = await _clinicController.GetAllClinics(1, 100);

            // Assert
            Assert.IsInstanceOfType(result, typeof(CreatedResult)); // Verifies that the result is Created
            var createdResult = result as CreatedResult;
            Assert.AreEqual(100, (createdResult.Value as List<ClinicResponse>).Count); // Verifies that 100 clinics are returned
            Assert.AreEqual("Clinic 1", ((List<ClinicResponse>)createdResult.Value)[0].Name); // Verifies the first clinic's name
        }

    }
}
