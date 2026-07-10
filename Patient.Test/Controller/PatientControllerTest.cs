using Microsoft.AspNetCore.Mvc;
using Moq;
using Patient.API.Controllers;
using Patient.Domain;
using Patient.Services;
using Patient.Services.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Patient.Test.Controller
{

    public class PatientControllerTest
    {


        private readonly Mock<IPatientService> _mockPatientService;

        private readonly PatientController _controller;
        public PatientControllerTest()
        {
            _mockPatientService = new Mock<IPatientService>();
            _controller = new PatientController(_mockPatientService.Object);
        }

        [Fact]
        public async Task Patient_Add_Should_Return_Patient()
        {
            //Arrange




            var inputPatient = new PatientDto
            {
                Name = "John Doe",
                Email = "john.doe@example.com",
                PhoneNumber = 1234567890
            };
            var expectedPatient = new Patien
            {
                Name = "John Doe",
                Email = "john.doe@example.com",
                PhoneNumber = 1234567890
            };

            //moq.Setup(x => x.Add(It.IsAny<PatientDto>())).ReturnsAsync(expectedPatient);
            _mockPatientService.Setup(x => x.Add(inputPatient)).ReturnsAsync(expectedPatient);


            //Act

            var result = (OkObjectResult)await _controller.AddPatient(inputPatient);

            //Assert


            Assert.Equal(expectedPatient, result.Value);


        }

        [Fact]
        public async Task Patient_Should_Handle_Exception()
        {

            //Arrange
            var inputPatient = new PatientDto
            {
                Name = "John Doe",
                Email = "john.doe@example.com",
                PhoneNumber = 1234567890
            };


            _mockPatientService.Setup(x => x.Add(inputPatient)).ThrowsAsync(new Exception("Test exception"));

            //Act
            //Assert

            var ex = await Assert.ThrowsAsync<Exception>(() => _controller.AddPatient(inputPatient));

            Assert.Equal("Test exception", ex.Message);
        }


        [Fact]

        public async Task Patient_Get_Should_Return_Patients()
        {
            //Arrange
            var expectedPatients = new List<Patien>
            {
                new Patien { Name = "John Doe", Email = "john.doe@example.com", PhoneNumber = 1234567890 },
                new Patien { Name = "Jane Smith", Email = "jane.smith@example.com", PhoneNumber = 0987654321 },


            };

            _mockPatientService.Setup(x => x.GetPatients()).ReturnsAsync(expectedPatients);

            //Act

            var result = (OkObjectResult)await _controller.GetPatients();

            //Assert

            Assert.Equal(expectedPatients, result.Value);


        }

        [Fact]
        public async Task Patient_Get_Should_Handle_Exception()
        {
            //Arrange
            _mockPatientService.Setup(x => x.GetPatients()).ThrowsAsync(new Exception("Test exception"));
            //Act
            //Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _controller.GetPatients());
            Assert.Equal("Test exception", ex.Message);
        }

        [Fact]
        public async Task Patient_Update_Should_Return_Updated_Patient()
        {
            //Arrange
            var inputPatient = new PatientDto
            {
                Name = "John Doe",
                Email = "john.Doe@gmail.com",
                PhoneNumber = 1234567890
            };
            var expectedPatient = new Patien
            {
                Name = "John Doe",
                Email = "john.Doe@gmail.com",
                PhoneNumber = 1234567890
            };

            _mockPatientService.Setup(x => x.Update(It.IsAny<int>(), inputPatient)).ReturnsAsync(expectedPatient);

            //Act

            var result = (OkObjectResult)await _controller.UpdatePatient(1, inputPatient);

            //Assert

            Assert.Equal(expectedPatient, result.Value);


        }


        [Fact]

        public async Task Patient_Update_Should_Handle_Exception()
        {
            //Arrange
            var inputPatient = new PatientDto
            {
                Name = "John Doe",
                Email = "john.doe@example.com",
                PhoneNumber = 1234567890
            };
            _mockPatientService.Setup(x => x.Update(It.IsAny<int>(), inputPatient)).ThrowsAsync(new Exception("Test exception"));

            //Act
            //Assert

            var ex = await Assert.ThrowsAsync<Exception>(() => _controller.UpdatePatient(1, inputPatient));

            Assert.Equal("Test exception", ex.Message);
        }



        [Fact]
        public async Task Patient_Delete_Should_Return_True()
        {
            //Arrange
            _mockPatientService.Setup(x => x.Delete(It.IsAny<int>())).ReturnsAsync(true);
            //Act
            var result = (OkObjectResult)await _controller.DeletePatient(1);
            //Assert
            Assert.Equal(true, result.Value);
        }

        [Fact]
        public async Task Patient_Delete_Should_Handle_Exception()
        {
            //Arrange
            _mockPatientService.Setup(x => x.Delete(It.IsAny<int>())).ThrowsAsync(new Exception("Test exception"));
            //Act
            //Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => _controller.DeletePatient(1));
            Assert.Equal("Test exception", ex.Message);
        }

        [Fact]
        public async Task Patient_Delete_Should_Return_False_On_Non_Existent_Patient()
        {
            //Arrange
            _mockPatientService.Setup(x => x.Delete(It.IsAny<int>())).ReturnsAsync(false);
            //Act
            var result = (OkObjectResult)await _controller.DeletePatient(1);
            //Assert
            Assert.Equal(false, result.Value);
        }



    }
}