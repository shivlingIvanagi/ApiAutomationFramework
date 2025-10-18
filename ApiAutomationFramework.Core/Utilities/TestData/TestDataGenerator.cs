namespace ApiAutomationFramework.Core.Utilities.TestData
{
    using System;
    using Bogus;

    public class TestDataGenerator
    {
        private static readonly Faker _faker = new Faker();

        public static string GenerateEmail() => _faker.Internet.Email();

        public static string GenerateUsername() => _faker.Internet.UserName();

        public static string GeneratePhone() => _faker.Phone.PhoneNumber();

        public static string GenerateGuid() => Guid.NewGuid().ToString();

        public static int GenerateRandomNumber(int min, int max) => _faker.Random.Int(min, max);

        public static DateTime GenerateFutureDate() => _faker.Date.Future();

        public static string GenerateFirstName() => _faker.Name.FirstName();

        public static string GenerateLastName() => _faker.Name.LastName();

        public static string GenerateCompany() => _faker.Company.CompanyName();

        public static string GenerateJobTitle() => _faker.Name.JobTitle();
    }
}
