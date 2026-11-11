using NUnit.Framework;
using WayOverBedtime.Data;

public class GuestSessionTests
{
    [SetUp]
    [TearDown]
    public void ClearSession()
    {
        GuestSession.Clear();
    }

    [Test]
    public void SaveLoadAndClearRoundTrip()
    {
        GuestSession.Save(new GuestSessionData
        {
            guestId = "guest-1",
            nickname = "MoonRabbit",
            bearerToken = "token-123",
            deletionId = "deletion-1"
        });

        GuestSessionData loaded = GuestSession.Load();
        Assert.IsTrue(loaded.IsRegistered);
        Assert.AreEqual("MoonRabbit", loaded.nickname);
        Assert.AreEqual("token-123", loaded.bearerToken);
        Assert.AreEqual("deletion-1", loaded.deletionId);

        GuestSession.Clear();
        Assert.IsFalse(GuestSession.Load().IsRegistered);
    }
}
