// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConfigTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A test class to test the <see cref="Config" /> deserialization.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace NetCoreMQTTExampleJsonConfig.Tests;

/// <summary>
///     A test class to test the <see cref="Config" /> deserialization.
/// </summary>
[TestClass]
public class ConfigTests
{
    /// <summary>
    ///     Checks that the port is read from the shipped configuration file.
    /// </summary>
    [TestMethod]
    public void ReadingTheShippedConfigReturnsThePort()
    {
        var config = TestDataProvider.GetShippedConfig();
        Assert.AreEqual(8883, config.Port);
    }

    /// <summary>
    ///     Checks that all users of the shipped configuration file are read.
    /// </summary>
    [TestMethod]
    public void ReadingTheShippedConfigReturnsAllUsers()
    {
        var config = TestDataProvider.GetShippedConfig();
        Assert.AreEqual(3, config.Users.Count);
        CollectionAssert.AreEqual(new[] { "Hans", "Hans2", "Hans3" }, config.Users.Select(u => u.UserName).ToArray());
    }

    /// <summary>
    ///     Checks that the passwords are read from the shipped configuration file. The password used to carry a
    ///     <see cref="JsonIgnoreAttribute"/>, which left it empty for every user and made every login fail.
    /// </summary>
    [TestMethod]
    public void ReadingTheShippedConfigReturnsThePasswords()
    {
        var config = TestDataProvider.GetShippedConfig();

        foreach (var user in config.Users)
        {
            Assert.AreEqual("Test", user.Password, $"The password of user {user.UserName} was not read.");
        }
    }

    /// <summary>
    ///     Checks that the topic lists are read from the shipped configuration file.
    /// </summary>
    [TestMethod]
    public void ReadingTheShippedConfigReturnsTheTopicLists()
    {
        var config = TestDataProvider.GetShippedConfig();
        var firstUser = config.Users.First();
        CollectionAssert.AreEqual(new[] { "a", "b/+", "c/#" }, firstUser.SubscriptionTopicLists.BlacklistTopics);
        CollectionAssert.AreEqual(new[] { "d", "e/+", "f/#" }, firstUser.SubscriptionTopicLists.WhitelistTopics);
        CollectionAssert.AreEqual(new[] { "a", "b/+", "c/#" }, firstUser.PublishTopicLists.BlacklistTopics);
        CollectionAssert.AreEqual(new[] { "d", "e/+", "f/#" }, firstUser.PublishTopicLists.WhitelistTopics);
    }

    /// <summary>
    ///     Checks that the client identifier prefix is read from the shipped configuration file.
    /// </summary>
    [TestMethod]
    public void ReadingTheShippedConfigReturnsTheClientIdPrefix()
    {
        var config = TestDataProvider.GetShippedConfig();
        var prefixUser = config.Users.Single(u => u.UserName == "Hans2");
        Assert.AreEqual("Test_", prefixUser.ClientIdPrefix);
        Assert.AreEqual(string.Empty, prefixUser.ClientId);
    }

    /// <summary>
    ///     Checks the defaults of the values that are not set in the shipped configuration file.
    /// </summary>
    [TestMethod]
    public void ValuesMissingInTheConfigFallBackToTheirDefaults()
    {
        var config = TestDataProvider.GetShippedConfig();
        var firstUser = config.Users.First();
        Assert.IsFalse(firstUser.ThrottleUser);
        Assert.IsNull(firstUser.MonthlyByteLimit);
    }

    /// <summary>
    ///     Checks that a user without the client identifier validation flag gets it switched on. The C# default
    ///     <c>false</c> used to switch the validation off for everybody who did not name the flag.
    /// </summary>
    [TestMethod]
    public void AUserWithoutTheValidationFlagValidatesItsClientId()
    {
        const string Json = """
                            {
                              "Port": 8883,
                              "Users": [
                                {
                                  "UserName": "Sepp",
                                  "ClientId": "Sepp",
                                  "Password": "Sepp"
                                }
                              ]
                            }
                            """;

        var config = JsonConvert.DeserializeObject<Config>(Json);
        Assert.IsNotNull(config);
        Assert.IsTrue(config.Users.Single().ValidateClientId);
    }

    /// <summary>
    ///     Checks that the shipped configuration file names the client identifier validation for every user. The
    ///     example shows both sides on purpose: Hans and Hans3 accept any client id, the prefix user Hans2 is the one
    ///     that has its client id checked.
    /// </summary>
    [TestMethod]
    public void TheShippedConfigNamesTheClientIdValidationForEveryUser()
    {
        var config = TestDataProvider.GetShippedConfig();

        Assert.IsFalse(config.Users.Single(u => u.UserName == "Hans").ValidateClientId);
        Assert.IsTrue(config.Users.Single(u => u.UserName == "Hans2").ValidateClientId);
        Assert.IsFalse(config.Users.Single(u => u.UserName == "Hans3").ValidateClientId);
    }

    /// <summary>
    ///     Checks that the prefix user of the shipped configuration file has its client identifier checked. Without
    ///     that flag the client identifier prefix is never compared against anything, which makes the second readme
    ///     example pointless.
    /// </summary>
    [TestMethod]
    public void TheShippedPrefixUserValidatesItsClientId()
    {
        var config = TestDataProvider.GetShippedConfig();
        var prefixUser = config.Users.Single(u => u.UserName == "Hans2");

        Assert.IsTrue(prefixUser.ValidateClientId);
        Assert.AreEqual("Test_", prefixUser.ClientIdPrefix);
    }

    /// <summary>
    ///     Checks that the throttling values are read.
    /// </summary>
    [TestMethod]
    public void ReadingAConfigWithThrottlingReturnsTheByteLimit()
    {
        const string Json = """
                            {
                              "Port": 8883,
                              "Users": [
                                {
                                  "UserName": "Sepp",
                                  "ClientId": "Sepp",
                                  "Password": "Sepp",
                                  "ThrottleUser": true,
                                  "MonthlyByteLimit": 1024
                                }
                              ]
                            }
                            """;

        var config = JsonConvert.DeserializeObject<Config>(Json);
        Assert.IsNotNull(config);
        var user = config.Users.Single();
        Assert.IsTrue(user.ThrottleUser);
        Assert.AreEqual(1024, user.MonthlyByteLimit);
    }

    /// <summary>
    ///     Checks that an empty configuration file does not throw and yields no users.
    /// </summary>
    [TestMethod]
    public void ReadingAnEmptyConfigReturnsNoUsers()
    {
        var config = JsonConvert.DeserializeObject<Config>("{}");
        Assert.IsNotNull(config);
        Assert.AreEqual(0, config.Port);
        Assert.AreEqual(0, config.Users.Count);
    }
}
