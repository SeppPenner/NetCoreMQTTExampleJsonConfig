// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to provide the test data used in the tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace NetCoreMQTTExampleJsonConfig.Tests;

/// <summary>
/// A class to provide the test data used in the tests.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The password used in the encryption tests. It is the same password the main program uses.
    /// </summary>
    public const string Password = "somePassword";

    /// <summary>
    /// The path of the shipped configuration file, copied into the test output directory.
    /// </summary>
    public static readonly string ConfigFileName = Path.Combine(AppContext.BaseDirectory, "TestData", "config.json");

    /// <summary>
    /// Reads the shipped configuration file the main program uses.
    /// </summary>
    /// <returns>The <see cref="Config"/> read from the shipped configuration file.</returns>
    public static Config GetShippedConfig()
    {
        var json = File.ReadAllText(ConfigFileName);
        return JsonConvert.DeserializeObject<Config>(json) ?? new();
    }
}
