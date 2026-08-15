# Project rules for Claude

## What this is

NetCoreMQTTExampleJsonConfig is a runnable example of an MQTT broker built on
[MQTTnet](https://github.com/dotnet/MQTTnet) that takes its users, their passwords and their topic
restrictions from a JSON configuration file. It is a code example, it is **not** published as a
NuGet package: no `GeneratePackageOnBuild`, no push script, no installer. There is also no setup
project, the deliverable is the console application itself.

One solution `src/NetCoreMQTTExampleJsonConfig.sln` with exactly two projects:

- `src/NetCoreMQTTExampleJsonConfig/NetCoreMQTTExampleJsonConfig.csproj`, `OutputType` `Exe`, the
  broker.
- `src/NetCoreMQTTExampleJsonConfig.Tests/NetCoreMQTTExampleJsonConfig.Tests.csproj`, MSTest. It was
  called `TopicCheckerTest` until version 1.0.13.0 and only covered `TopicChecker`.

Layout inside `src/NetCoreMQTTExampleJsonConfig`:

- `Program.cs`: everything the broker does. `Main` loads the certificate, configures Serilog, reads
  the configuration and wires four MQTTnet handlers: `ValidateConnectionAsync`,
  `InterceptSubscriptionAsync`, `InterceptApplicationMessagePublishAsync` and
  `ClientDisconnectedAsync`. The private helpers `GetClientIdPrefix`, `IsUserThrottled`,
  `ReadConfiguration` and the three `LogMessage` overloads do one thing each, keep new logic in that
  shape.
- `TopicChecker.cs`: the topic matching, a `static` class with the single method `Regex`. It is the
  only part of the broker that is unit tested, because it is the only part without I/O.
- `Config.cs`, `User.cs`, `TopicTuple.cs`: the shape of `config.json`, deserialized with
  Newtonsoft.Json.
- `AesCryptor.cs` plus `IAesCryptor.cs`: encrypts `config.json` in place and decrypts it back to a
  string. The encryption itself comes from the NuGet package
  [SharpAESCrypt](https://www.nuget.org/packages/SharpAESCrypt/).
- `DateTimeExtensions.cs`, `DateTimeOffsetExtensions.cs`: `EndOfCurrentMonth` for the throttling
  cache expiry, and the time zone offset it needs.
- `GlobalUsings.cs`: all usings of the project, including the alias `Crypt`.
- `config.json`, `certificate.pfx`, `cert.pem`, `key.pem`: the shipped example data. `config.json`
  and `certificate.pfx` are copied to the output directory on every build.

Layout inside `src/NetCoreMQTTExampleJsonConfig.Tests`:

- `TopicCheckerTestsPlusOperator.cs`, `TopicCheckerTestsCrossOperator.cs`,
  `TopicCheckerTestsMultipleOperators.cs`: the topic matching, one class per operator.
- `ConfigTests.cs`: the deserialization of the shipped `config.json`, including the regression test
  for the password (see the quirk below), the defaults and the throttling values.
- `AesCryptorTests.cs`: the roundtrip, the appended `.aes` extension, the removal of the plain file,
  overwriting an existing file, a wrong password and a missing file.
- `DateTimeExtensionsTests.cs`: the end of the month including leap years, and the hard coded offset.
- `TestDataProvider.cs`: the password and the access to the shipped configuration file that the test
  classes share. The `config.json` of the broker project is linked into `TestData\config.json` of the
  test output, so the tests check the file that is really shipped instead of a copy that can drift.

Repository root: `README.md` (the only user documentation, with the JSON samples and the table of
supported characters), `Changelog.md`, `License.txt` (MIT), `.gitattributes` and `.gitignore`. The
`.editorconfig` sits in `src`, not in the root. There is no `Updating.md`, no `HowToUse.md` and no
screenshots.

## Build

```powershell
dotnet build src/NetCoreMQTTExampleJsonConfig.sln
```

```powershell
dotnet test src/NetCoreMQTTExampleJsonConfig.sln
```

- Single target framework `net10.0` in both projects, no multi-targeting, no `RuntimeIdentifiers`.
  Nothing in the code is Windows specific.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in both projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
  This has bitten the repository before: the state before version 1.0.13.0 did not compile at all
  because `SYSLIB0057` turned into an error.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.13-1` for the first
  commit after tag `1.0.13`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. Several private feeds are configured globally on this machine; if one of
  them answers 404 for public packages, restore fails with `NU1301`. Then build with an explicit
  source: `dotnet build src/NetCoreMQTTExampleJsonConfig.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/NetCoreMQTTExampleJsonConfig.Tests`, which
  follows the same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`,
  `MSTest.TestAdapter`, `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`.
  `dotnet test` runs 36 tests, they need no network and no broker. Each test of `AesCryptorTests`
  writes into its own directory below `Path.GetTempPath()` and deletes it afterwards, so a test run
  leaves the working tree untouched. Never claim a test run happened without running it.
- Beyond the tests, a behaviour change in the connection handling is only proven by a real client.
  Publish to a scratch directory, start the executable and connect an MQTTnet client to
  `localhost:8883` over TLS 1.2 with the certificate validation disabled. The four cases that must
  hold: `Hans` / `Test` with client id `Hans` gets `Success`, the same client id again gets
  `ClientIdentifierNotValid`, a wrong password gets `BadUserNameOrPassword` and an unknown user gets
  `BadUserNameOrPassword`. The unit tests cannot see any of this.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. The only other pragma in the
  code is `Serilog004` around the conditional message template in `LogMessage`. Do not add further
  ones. The comment text in the global usings block is German because Visual Studio generated it,
  leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). `Program` is static throughout, so it
  has no `this.` anywhere, that is not an inconsistency.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **The certificate must be handed to MQTTnet as an object.** `WithEncryptionCertificate` has an
  overload taking a `byte[]`, and the code used to call it with `certificate.Export(X509ContentType.Pfx)`.
  The re-imported copy loses access to its private key, so every TLS handshake died with
  `CryptographicException: Das angeforderte Objekt wurde nicht gefunden` and no client could ever
  connect. Fixed in 1.0.13.0 by passing the `X509Certificate2` itself. Do not reintroduce the export.
- **`X509CertificateLoader`, not the constructor.** `new X509Certificate2(path, password, flags)` is
  obsolete since .NET 9 (`SYSLIB0057`) and therefore a build error here.
- **The password of a user must not be `[JsonIgnore]`d.** It carried that attribute from version
  1.0.6.0 to 1.0.12.0, which left `User.Password` empty for every user, so `args.Password != currentUser.Password`
  was always true and nobody could log in. `ConfigTests.ReadingTheShippedConfigReturnsThePasswords`
  is the regression test, it fails the moment the attribute comes back.
- **`User.ValidateClientId` defaults to `true` and the shipped `config.json` names it for every
  user.** The flag exists to let a single user connect with any client id, so the C# default `false`
  silently switched the client id validation off for every user that did not name it, the readme
  samples included. The default is `true` since version 1.0.14.0. The example configuration writes
  the flag out for all three users on purpose and shows both sides: `Hans` and `Hans3` accept any
  client id, the prefix user `Hans2` has its client id checked against `Test_`, which is the only
  user that exercises the prefix check. `ConfigTests` pins the default and all three values.
- **A client identifier prefix is checked with `StartsWith`.** Until version 1.0.14.0 the prefix was
  only registered in `ClientIdPrefixesUsed` and never compared, so a user with a `ClientIdPrefix`
  was accepted with any client identifier at all. The check runs before the prefix is registered,
  otherwise a rejected client would still add its prefix to that list.
- **`clientIds` has to be filled and it is concurrent.** The collection exists to reject a client id
  that is already connected, `ClientDisconnectedAsync` removes from it, but until 1.0.13.0 nothing
  ever added to it, so the check was dead code. Entries are added on both success paths of
  `ValidateConnectionAsync`. It is a `ConcurrentDictionary` since 1.0.14.0, a `HashSet` cannot carry
  the connection and disconnection handlers of the MQTT server, which run on more than one thread.
  The `TryAdd` result decides, a second client with the same identifier is rejected there and not by
  the `ContainsKey` check at the top of the method, which only saves the lookup work.
- **The configuration file encrypts itself on first start.** `ReadConfiguration` reads `config.json`,
  encrypts it to `config.json.aes` and deletes the plain file. Every later start finds no
  `config.json` and decrypts `config.json.aes` instead. That means the build output directory looks
  different before and after the first run, and a changed `config.json` only takes effect if the
  `.aes` file is deleted or the project is rebuilt (the file is copied with `CopyToOutputDirectory=Always`).
- **The encryption password is a constant in the source.** `Program.Password` is `somePassword`.
  It is an example, and the tests use the same value through `TestDataProvider.Password`.
- **The package id changed, the old one is dead.** Up to version 1.0.12.0 this repository referenced
  `SharpAESCrypt.dll`, whose last release 1.3.4 is from 2019, with the alias
  `Crypt = SharpAESCrypt.SharpAESCrypt`. The maintained continuation by the same author is the
  package id `SharpAESCrypt` with the class `SharpAESCrypt.AESCrypt`, referenced since 1.0.13.0. Do
  not "restore" the old id, `dotnet list package --outdated` cannot see the switch because both ids
  look up to date on their own. New `config.json.aes` files are written in file format 3 instead of
  2; reading stays backwards compatible, the other direction does not.
- **The `Crypt` alias.** `GlobalUsings.cs` aliases the static entry point of the encryption library,
  so the call sites in `AesCryptor.cs` read `Crypt.Encrypt` and `Crypt.Decrypt` and the library can
  be swapped in exactly one line. The alias was originally needed because the old package named its
  class like its namespace, it is kept because it still earns its place.
- **`GetTimeZoneOffset` asks the local time zone.** It returns `TimeZoneInfo.Local.GetUtcOffset` for
  the given date, daylight saving time included. Until version 1.0.14.0 it returned a hard coded one
  or two hours, which is only correct for Central Europe. It is used to compute the expiry of the
  throttling cache entry, so `DateTimeExtensionsTests` compares against `TimeZoneInfo.Local` instead
  of a literal.
- **Debug builds open an unencrypted endpoint.** `Main` adds `WithDefaultEndpoint` on port 1883 only
  under `#if DEBUG`. A Release build listens on the configured port over TLS 1.2 and nothing else.
- **The connection log never contains a password.** `LogMessage(ValidatingConnectionEventArgs, bool)`
  writes `New connection: ...` for an accepted client and `Connection failed for clientId = ...` for
  a rejected one, and the `bool` says which of the two it is. Until version 1.0.14.0 that parameter
  was called `showPassword`, every rejection logged the plaintext password next to the executable
  and every line started with `New connection`, so the log said nothing about the decision. Do not
  put the password back in for debugging.
- **`TopicChecker.Regex` replaces `+` and `#` with a literal character class.** That is why the
  README lists the supported characters one by one: a topic containing anything outside that class
  never matches a wildcard. Do not "simplify" the class, the tests pin the behaviour.
- **The certificate is a throwaway.** `certificate.pfx`, `cert.pem` and `key.pem` are a self signed
  test certificate with the password `test`, regenerated in 1.0.13.0 because the original one had
  expired in June 2020 and replaced again in 1.0.14.0 by the certificate that all four MQTT example
  repositories share. It is valid until 2036-12-31, and the same three files sit in
  `NetCoreMQTTExampleDapperConfig`, `NetCoreMQTTExampleIdentityConfig` and
  `NetCoreMQTTExampleJsonConfigHashedPasswords`, so replacing it here means replacing it there as
  well. `.gitattributes` marks `*.pfx` as `binary` so that git never normalizes line endings in it.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
- **`src/NetCoreMQTTExampleJsonConfig.sln.DotSettings`** is tracked and holds nothing but a ReSharper
  user dictionary. Leave it alone.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.13.0 (2026-08-14)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.13`, `1.0.12`, ...). The
   existing tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.13.0`), the tag has three (`1.0.13`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.13-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
