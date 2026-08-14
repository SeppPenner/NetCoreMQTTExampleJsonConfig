// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AesCryptorTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A test class to test the <see cref="AesCryptor" />.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace NetCoreMQTTExampleJsonConfig.Tests;

/// <summary>
///     A test class to test the <see cref="AesCryptor" />.
/// </summary>
[TestClass]
public class AesCryptorTests
{
    /// <summary>
    ///     The directory each test writes into. It is created before and deleted after every test, so that a test run
    ///     leaves neither the working tree nor the temp directory behind.
    /// </summary>
    private string testDirectory = string.Empty;

    /// <summary>
    ///     Creates the test directory.
    /// </summary>
    [TestInitialize]
    public void CreateTestDirectory()
    {
        this.testDirectory = Path.Combine(Path.GetTempPath(), $"NetCoreMQTTExampleJsonConfig_{Guid.NewGuid():N}");
        Directory.CreateDirectory(this.testDirectory);
    }

    /// <summary>
    ///     Deletes the test directory.
    /// </summary>
    [TestCleanup]
    public void DeleteTestDirectory()
    {
        if (Directory.Exists(this.testDirectory))
        {
            Directory.Delete(this.testDirectory, true);
        }
    }

    /// <summary>
    ///     Checks that encrypting writes the file with the appended .aes extension and removes the plain file.
    /// </summary>
    [TestMethod]
    public void EncryptingWritesTheAesFileAndRemovesThePlainFile()
    {
        var fileName = this.WriteConfigFile();
        using var aesCryptor = new AesCryptor();
        aesCryptor.EncryptFile(fileName, TestDataProvider.Password);

        Assert.IsFalse(File.Exists(fileName), "The plain file was not removed.");
        Assert.IsTrue(File.Exists($"{fileName}.aes"), "The encrypted file was not written.");
    }

    /// <summary>
    ///     Checks that a file survives the encrypt and decrypt roundtrip unchanged.
    /// </summary>
    [TestMethod]
    public void EncryptingAndDecryptingReturnsTheOriginalContent()
    {
        var fileName = this.WriteConfigFile();
        var originalContent = File.ReadAllText(fileName);

        using var aesCryptor = new AesCryptor();
        aesCryptor.EncryptFile(fileName, TestDataProvider.Password);
        var decrypted = aesCryptor.DecryptFile(fileName, TestDataProvider.Password);

        Assert.AreEqual(originalContent, decrypted);
    }

    /// <summary>
    ///     Checks that the decrypted content is still valid configuration, which is what the main program relies on.
    /// </summary>
    [TestMethod]
    public void TheDecryptedContentIsStillAValidConfiguration()
    {
        var fileName = this.WriteConfigFile();

        using var aesCryptor = new AesCryptor();
        aesCryptor.EncryptFile(fileName, TestDataProvider.Password);
        var decrypted = aesCryptor.DecryptFile(fileName, TestDataProvider.Password);

        var config = JsonConvert.DeserializeObject<Config>(decrypted);
        Assert.IsNotNull(config);
        Assert.AreEqual(8883, config.Port);
        Assert.AreEqual(3, config.Users.Count);
        Assert.AreEqual("Test", config.Users.First().Password);
    }

    /// <summary>
    ///     Checks that encrypting overwrites an encrypted file that is already there.
    /// </summary>
    [TestMethod]
    public void EncryptingOverwritesAnExistingEncryptedFile()
    {
        var fileName = this.WriteConfigFile();
        using var aesCryptor = new AesCryptor();
        aesCryptor.EncryptFile(fileName, TestDataProvider.Password);

        File.WriteAllText(fileName, "{ \"Port\": 1883 }");
        aesCryptor.EncryptFile(fileName, TestDataProvider.Password);

        var decrypted = aesCryptor.DecryptFile(fileName, TestDataProvider.Password);
        Assert.AreEqual("{ \"Port\": 1883 }", decrypted);
    }

    /// <summary>
    ///     Checks that decrypting with a wrong password throws.
    /// </summary>
    [TestMethod]
    public void DecryptingWithAWrongPasswordThrowsAWrongPasswordException()
    {
        var fileName = this.WriteConfigFile();
        using var aesCryptor = new AesCryptor();
        aesCryptor.EncryptFile(fileName, TestDataProvider.Password);

        Assert.ThrowsExactly<WrongPasswordException>(() => aesCryptor.DecryptFile(fileName, "WrongPW"));
    }

    /// <summary>
    ///     Checks that decrypting a file that is not there throws.
    /// </summary>
    [TestMethod]
    public void DecryptingAMissingFileThrowsAFileNotFoundException()
    {
        var fileName = Path.Combine(this.testDirectory, "DoesNotExist.json");
        using var aesCryptor = new AesCryptor();

        Assert.ThrowsExactly<FileNotFoundException>(() => aesCryptor.DecryptFile(fileName, TestDataProvider.Password));
    }

    /// <summary>
    ///     Writes the shipped configuration file into the test directory.
    /// </summary>
    /// <returns>The path of the written file.</returns>
    private string WriteConfigFile()
    {
        var fileName = Path.Combine(this.testDirectory, "config.json");
        File.Copy(TestDataProvider.ConfigFileName, fileName);
        return fileName;
    }
}
