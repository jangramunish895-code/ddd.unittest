using Moq;
using Patient.Domain;
using Patient.Repository;
using Patient.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Patient.Test.Service
{
    public class PatientServiceTests
    {
        private readonly Mock<IPatientRepostiory> _patientRepostioryMock;
        private readonly PatientService _patientService;
        public PatientServiceTests()
        {
            _patientRepostioryMock = new Mock<IPatientRepostiory>();
            _patientService = new PatientService(_patientRepostioryMock.Object);
        }


        [Fact]
        public async Task Add_Should_Return_Patient()
        {
            // Arrange
            var inputPatientDto = new Patient.Services.Dtos.PatientDto
            {
                Name = "John Doe",
                Email = "john.doe@example.com"
            };

            var expectedPatient = new Patien
            {
                Name = "John Doe",
                Email = "john.doe@example.com"
            };


            _patientRepostioryMock.Setup(repo => repo.Add(It.IsAny<Patien>())).ReturnsAsync(expectedPatient);
            //Act

            var result = await _patientService.Add(inputPatientDto);

            // Assert
            Assert.Equal(expectedPatient, result);


        }



      

    }
}
