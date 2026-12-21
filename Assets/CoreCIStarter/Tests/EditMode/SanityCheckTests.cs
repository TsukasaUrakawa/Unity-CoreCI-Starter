using NUnit.Framework;

namespace CoreCIStarter.Tests.EditMode
{
    public sealed class SanityCheckTests
    {
        [Test]
        public void TestRunner_IsConfiguredCorrectly()
        {
            Assert.That(true, Is.True);
        }
    }
}
