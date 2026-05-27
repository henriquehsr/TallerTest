using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Extensions.Configuration;

namespace TechTallerTest
{
    [TestClass]
    public class UnitTestProducts
    {
        [TestMethod]
        public void ValidationProduct()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { ApiKeyValidation.Constants.ApiKeyName, "test-api-key" }
                })
                .Build();

            var apiKeyValidation = new ApiKeyValidation(config);

            Assert.IsTrue(apiKeyValidation.IsValidApiKey("test-api-key"));
            Assert.IsFalse(apiKeyValidation.IsValidApiKey("wrong-key"));
            Assert.IsFalse(apiKeyValidation.IsValidApiKey(""));
        }
    }
}
