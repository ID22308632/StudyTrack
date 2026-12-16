using System.Text.Json;
using StudyTrack.Helpers;
using StudyTrack.Models;
using StudyTrack.Services;

namespace StudyTrack.Tests;

public class SettingsServiceTests : IDisposable
{
    // xUnit creates a separate instance and a unique directory for every case.
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("StudyTrackSettingsTests-");
    private readonly string path;
    private readonly SettingsService service;

    public SettingsServiceTests()
    {
        path = Path.Combine(folder.FullName, "settings.json");
        service = new SettingsService(path);
    }

    public void Dispose()
    {
        folder.Delete(recursive: true);
        Assert.False(Directory.Exists(folder.FullName));
    }

    private static AppSettings Preferences(bool enabled, int hours, string theme) => new AppSettings
    {
        RemindersEnabled = enabled,
        ReminderHoursBefore = hours,
        Theme = theme
    };

    private static void AssertPreferences(AppSettings actual, bool enabled, int hours, string theme)
    {
        Assert.Equal(enabled, actual.RemindersEnabled);
        Assert.Equal(hours, actual.ReminderHoursBefore);
        Assert.Equal(theme, actual.Theme);
    }

    // Defaults and storage

    [Fact]
    public void Load_MissingFileReturnsIndependentDefaultsWithoutWriting()
    {
        var first = service.Load();
        AssertPreferences(first, true, 24, "Light");
        first.RemindersEnabled = false;
        first.ReminderHoursBefore = 1;
        first.Theme = "Dark";

        var second = service.Load();

        Assert.NotSame(first, second);
        AssertPreferences(second, true, 24, "Light");
        Assert.Empty(folder.GetFileSystemInfos());
    }

    [Fact]
    public void MissingParent_LoadLeavesItMissingAndSaveCreatesIt()
    {
        string directory = Path.Combine(folder.FullName, "nested", "preferences");
        var nested = new SettingsService(Path.Combine(directory, "settings.json"));

        AssertPreferences(nested.Load(), true, 24, "Light");
        Assert.False(Directory.Exists(directory));

        nested.Save(Preferences(false, 12, "Dark"));

        Assert.True(File.Exists(Path.Combine(directory, "settings.json")));
        AssertPreferences(nested.Load(), false, 12, "Dark");
    }

    [Theory]
    [InlineData(true, 1, "Dark")]
    [InlineData(false, 24, "Light")]
    [InlineData(false, 168, "Dark")]
    public void Save_WritesAllPreferencesAndNewServiceLoadsThem(bool enabled, int hours, string theme)
    {
        service.Save(Preferences(enabled, hours, theme));

        using var json = JsonDocument.Parse(File.ReadAllText(path));
        var root = json.RootElement;
        Assert.Equal(enabled, root.GetProperty("RemindersEnabled").GetBoolean());
        Assert.Equal(hours, root.GetProperty("ReminderHoursBefore").GetInt32());
        Assert.Equal(theme, root.GetProperty("Theme").GetString());
        AssertPreferences(new SettingsService(path).Load(), enabled, hours, theme);
        Assert.False(File.Exists(path + ".tmp"));
    }

    [Fact]
    public void Save_ReplacesPreviousSettingsAndLeavesOnlyTheFinalFile()
    {
        service.Save(Preferences(false, 168, "Dark"));
        var earlier = service.Load();

        service.Save(Preferences(true, 2, "Light"));

        AssertPreferences(earlier, false, 168, "Dark");
        AssertPreferences(service.Load(), true, 2, "Light");
        Assert.Equal(path, Assert.Single(folder.GetFiles()).FullName);
    }

    [Fact]
    public void SeparatePaths_KeepPreferencesIndependent()
    {
        var other = new SettingsService(Path.Combine(folder.FullName, "other.json"));
        service.Save(Preferences(false, 16, "Dark"));

        other.Save(Preferences(true, 4, "Light"));

        AssertPreferences(service.Load(), false, 16, "Dark");
        AssertPreferences(other.Load(), true, 4, "Light");
    }

    // Validation runs before any attempt to write the temporary file.

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(169)]
    [InlineData(int.MaxValue)]
    public void Save_InvalidHoursPreserveExistingFile(int hours)
    {
        service.Save(Preferences(false, 48, "Dark"));
        string original = File.ReadAllText(path);

        var error = Assert.Throws<ValidationException>(() => service.Save(Preferences(true, hours, "Light")));

        Assert.Equal("Reminder hours must be between 1 and 168.", error.Message);
        Assert.Equal(original, File.ReadAllText(path));
        Assert.False(File.Exists(path + ".tmp"));
    }

    [Fact]
    public void Save_NullSettingsRejectedBeforeWriting()
    {
        var error = Assert.Throws<ValidationException>(() => service.Save(null!));

        Assert.Equal("Settings are required.", error.Message);
        Assert.Empty(folder.GetFiles());
    }

    // ThemeManager chooses the display theme. The service preserves non-null strings.

    [Theory]
    [InlineData("dark")]
    [InlineData("DaRk")]
    [InlineData("light")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" Dark ")]
    [InlineData("Ocean")]
    public void Theme_NonNullNamesRoundTripWithoutNormalization(string theme)
    {
        service.Save(Preferences(false, 8, theme));

        AssertPreferences(service.Load(), false, 8, theme);
    }

    [Fact]
    public void Theme_NullIsWrittenAsNullAndLoadsAsLightWithoutLosingReminders()
    {
        service.Save(Preferences(false, 8, null!));

        using var json = JsonDocument.Parse(File.ReadAllText(path));
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("Theme").ValueKind);
        AssertPreferences(service.Load(), false, 8, "Light");
    }

    // JSON recovery

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n\t")]
    [InlineData("{bad json}")]
    [InlineData("{\"RemindersEnabled\":false,")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("""{"RemindersEnabled":"false","Theme":"Dark"}""")]
    [InlineData("""{"ReminderHoursBefore":"12","Theme":"Dark"}""")]
    [InlineData("""{"RemindersEnabled":false,"Theme":42}""")]
    public void Load_UnusableJsonReturnsFullDefaultsWithoutRewritingFile(string contents)
    {
        File.WriteAllText(path, contents);

        var settings = service.Load();

        AssertPreferences(settings, true, 24, "Light");
        Assert.Equal(contents, File.ReadAllText(path));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(169)]
    [InlineData(int.MaxValue)]
    public void Load_InvalidHoursDiscardOtherPreferencesForThisRead(int hours)
    {
        string contents = JsonSerializer.Serialize(Preferences(false, hours, "Dark"));
        File.WriteAllText(path, contents);

        var settings = service.Load();

        AssertPreferences(settings, true, 24, "Light");
        Assert.Equal(contents, File.ReadAllText(path));
    }

    [Theory]
    [InlineData("{}", true, 24, "Light")]
    [InlineData("""{"ReminderHoursBefore":3,"Theme":"Dark"}""", true, 3, "Dark")]
    [InlineData("""{"RemindersEnabled":false,"Theme":"Dark"}""", false, 24, "Dark")]
    [InlineData("""{"RemindersEnabled":false,"ReminderHoursBefore":6}""", false, 6, "Light")]
    [InlineData("""{"remindersenabled":false,"THEME":"Dark","extra":7}""", false, 24, "Dark")]
    public void Load_UsesDefaultsOnlyForMissingFieldsAndIgnoresUnknownKeys(
        string contents, bool enabled, int hours, string theme)
    {
        File.WriteAllText(path, contents);

        AssertPreferences(service.Load(), enabled, hours, theme);
    }

    // Exercise Windows file errors only inside this test's temporary directory.

    [Fact]
    public void Load_ExclusivelyLockedFileFallsBackWithoutLosingSavedPreferences()
    {
        service.Save(Preferences(false, 6, "Dark"));

        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            AssertPreferences(service.Load(), true, 24, "Light");
        }

        AssertPreferences(service.Load(), false, 6, "Dark");
    }

    [Fact]
    public void Save_FileBlockingParentDirectoryWrapsFailureAndPreservesBlocker()
    {
        File.WriteAllText(path, "existing file");
        var blocked = new SettingsService(Path.Combine(path, "nested.json"));

        var error = Assert.Throws<InvalidOperationException>(() => blocked.Save(new AppSettings()));

        Assert.Equal("Could not save your settings. Please try again.", error.Message);
        Assert.IsAssignableFrom<IOException>(error.InnerException);
        Assert.Equal("existing file", File.ReadAllText(path));
    }

    [Fact]
    public void Save_BlockedReplacementPreservesOriginalCleansUpAndAllowsRetry()
    {
        service.Save(Preferences(true, 12, "Light"));
        // Allow reads but deny replacement of the destination on Windows.
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var error = Assert.Throws<InvalidOperationException>(() =>
                service.Save(Preferences(true, 12, "Dark")));
            Assert.NotNull(error.InnerException);
        }

        AssertPreferences(service.Load(), true, 12, "Light");
        Assert.Equal(path, Assert.Single(folder.GetFiles()).FullName);

        service.Save(Preferences(false, 36, "Light"));
        AssertPreferences(service.Load(), false, 36, "Light");
        Assert.Equal(path, Assert.Single(folder.GetFiles()).FullName);
    }

    [Fact]
    public void Save_LeavesUnrelatedTemporaryFileAloneOnFailureAndSuccess()
    {
        service.Save(Preferences(true, 12, "Light"));
        string unrelated = path + ".tmp";
        File.WriteAllText(unrelated, "another writer");

        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Assert.Throws<InvalidOperationException>(() => service.Save(Preferences(false, 6, "Dark")));
        }

        Assert.Equal("another writer", File.ReadAllText(unrelated));
        service.Save(Preferences(false, 6, "Dark"));

        Assert.Equal("another writer", File.ReadAllText(unrelated));
        AssertPreferences(service.Load(), false, 6, "Dark");
        Assert.Equal(2, folder.GetFiles().Length);
    }
}
