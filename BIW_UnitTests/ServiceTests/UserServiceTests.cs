using BIW_Application.Services;

namespace BIW_Application.Tests
{
    [TestClass]
    public class UserServiceTests
    {
        [TestMethod]
        public void Register_NewUser_ReturnsTrue_And_CanValidateCredentials()
        {
            var svc = new UserService();
            var user = "alice";
            var pass = "Password123!";

            var registered = svc.Register(user, pass);
            Assert.IsTrue(registered);

            var validated = svc.ValidateCredentials(user, pass);
            Assert.IsNotNull(validated);
            Assert.AreEqual(user, validated!.Username);
        }

        [TestMethod]
        public void Register_DuplicateUser_ReturnsFalse()
        {
            var svc = new UserService();
            var user = "bob";
            var pass = "p";

            Assert.IsTrue(svc.Register(user, pass));
            Assert.IsFalse(svc.Register(user, pass));
        }

        [TestMethod]
        public void RefreshToken_Save_Validate_And_Remove_Works()
        {
            var svc = new UserService();
            var user = "carol";
            var pass = "p2";
            svc.Register(user, pass);

            var refresh = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            var expiry = DateTime.UtcNow.AddDays(1);

            svc.SaveRefreshToken(user, refresh, expiry);

            var fetched = svc.GetByUsername(user);
            Assert.IsNotNull(fetched);
            Assert.AreEqual(refresh, fetched!.RefreshToken);

            Assert.IsTrue(svc.ValidateRefreshToken(user, refresh));
            Assert.AreEqual(fetched, svc.GetByRefreshToken(refresh));
            svc.RemoveRefreshToken(user);
            Assert.IsFalse(svc.ValidateRefreshToken(user, refresh));
            Assert.IsNull(fetched.RefreshToken);
        }
    }
}
