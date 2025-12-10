using Microsoft.VisualStudio.TestTools.UnitTesting;
using FinalExamV1.Controllers;
using FinalExamV1.Models;
using FinalExamV1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace FinalExamV1.Tests
{
    [TestClass]
    public class EmployeesTests
    {
        [TestMethod]
        public async Task Index_ReturnsAViewResult_WithAListOfEmployees()
        {   
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestEmployeeDb") 
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Employees.Add(new Employee { Id = 1, FullName = "Test User", Email = "test@test.com", Department = "IT" });
                context.SaveChanges();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var controller = new EmployeesController(context);
                var result = await controller.Index();

                Assert.IsInstanceOfType(result, typeof(ViewResult)); 

                var viewResult = result as ViewResult;
                var model = viewResult.Model as List<Employee>;

                Assert.AreEqual(1, model.Count); 
            }
        }

        [TestMethod]
        public void EmployeeModel_Validation_ShouldFail_WhenNameIsMissing()
        {
            var employee = new Employee
            {
                Email = "test@test.com",
                Department = "HR"
            };

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(employee, null, null);
            bool isValid = Validator.TryValidateObject(employee, validationContext, validationResults, true);

            Assert.IsFalse(isValid);

            bool hasNameError = validationResults.Exists(r => r.MemberNames.Contains("FullName"));
            Assert.IsTrue(hasNameError, "Validation should have failed for FullName");
        }
    }
}