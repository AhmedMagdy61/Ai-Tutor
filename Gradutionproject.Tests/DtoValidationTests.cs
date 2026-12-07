using System.ComponentModel.DataAnnotations;
using Gradutionproject.ViewModel;
using Xunit;

namespace Gradutionproject.Tests
{
    // These tests check the [Required], [EmailAddress] and [RegularExpression]
    // rules on RegisterModel. They run the same validation ASP.NET runs for you.
    public class RegisterModelValidationTests
    {
        private static RegisterModel ValidModel()
        {
            return new RegisterModel
            {
                Username = "ahmed",
                Email = "ahmed@example.com",
                Password = "Pass123!",
                EmailParent = "parent@example.com",
                PhoneParent = "01012345678"
            };
        }

        private static List<ValidationResult> Validate(object model)
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
            return results;
        }

        [Fact]
        public void ValidModel_HasNoErrors()
        {
            Assert.Empty(Validate(ValidModel()));
        }

        [Fact]
        public void InvalidEmail_IsRejected()
        {
            var model = ValidModel();
            model.Email = "not-an-email";

            Assert.NotEmpty(Validate(model));
        }

        [Fact]
        public void MissingUsername_IsRejected()
        {
            var model = ValidModel();
            model.Username = null;

            Assert.NotEmpty(Validate(model));
        }

        [Theory]
        [InlineData("12345")]        // too short
        [InlineData("02012345678")]  // does not start with 01
        [InlineData("0101234567a")]  // contains a letter
        public void BadParentPhone_IsRejected(string phone)
        {
            var model = ValidModel();
            model.PhoneParent = phone;

            Assert.NotEmpty(Validate(model));
        }
    }
}
