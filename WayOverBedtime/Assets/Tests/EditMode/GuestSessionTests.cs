using NUnit.Framework;
using WayOverBedtime.Data;

public class GuestSessionTests
{
#if UNITY_EDITOR
    private string previousRoot;
    private string fixtureRoot;

    [SetUp]
    public void UseIsolatedGuest()
    {
        previousRoot = LocalStore.EditorRootOverride;
        fixtureRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "wob-guest-" + System.Guid.NewGuid());
        LocalStore.EditorRootOverride = fixtureRoot;
    }

    [TearDown]
    public void RestoreStore()
    {
        LocalStore.EditorRootOverride = previousRoot;
        if (System.IO.Directory.Exists(fixtureRoot)) System.IO.Directory.Delete(fixtureRoot, true);
    }
#endif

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
#if UNITY_EDITOR
    [Test] public void FailedPersistenceReportsFailureWithoutClaimingRegistration()
    {
        string previous=LocalStore.EditorRootOverride;
        string obstruction=System.IO.Path.Combine(System.IO.Path.GetTempPath(),System.Guid.NewGuid().ToString());
        try
        {
            System.IO.File.WriteAllText(obstruction,"preserve"); LocalStore.EditorRootOverride=obstruction;
            Assert.IsFalse(GuestSession.TrySave(new GuestSessionData {guestId="guest",bearerToken="fixture"},out var error));
            Assert.IsNotEmpty(error); Assert.AreEqual("preserve",System.IO.File.ReadAllText(obstruction));
        }
        finally { LocalStore.EditorRootOverride=previous; System.IO.File.Delete(obstruction); }
    }
#endif
}
