using FractalAudioSwitcher.Audio;
using FractalAudioSwitcher.Configuration;
using FractalAudioSwitcher.Hid;
using FractalAudioSwitcher.Switching;

// Exercise the production preference-saving path without COM, HID, or live user settings.
var directory = Path.Combine(AppContext.BaseDirectory, "test-data", Guid.NewGuid().ToString("N"));
var store = new AppSettingsStore(Path.Combine(directory, "config.json"));
var settings = new AppSettings
{
    RestoreEndpointId = "outdated-speaker-id",
    RestoreEndpointNameHint = "Speakers (Beosound Explore)",
    PollIntervalMs = 1700,
    DebounceMs = 650
};
store.Save(settings);

var headset = new AudioEndpoint("headset-id", "Headset Earphone (Fractal Scape Dongle)", DeviceState.Active, false, false);
var speaker = new AudioEndpoint("current-speaker-id", "Speakers (Beosound Explore)", DeviceState.Active, true, true);
Check(CoreAudioController.TryRememberRestoreEndpoint(speaker, headset, settings, store), "Replace outdated ID with current Windows speaker");
CheckSaved(speaker, "Persist current speaker for later restoration");

var secondSpeaker = speaker with { Id = "different-speaker-id", FriendlyName = "Desktop Speakers" };
Check(CoreAudioController.TryRememberRestoreEndpoint(secondSpeaker, headset, settings, store), "Remember a different speaker on a later cycle");
CheckSaved(secondSpeaker, "Later cycle replaces previous preference");

var before = File.ReadAllText(store.Path);
Check(!CoreAudioController.TryRememberRestoreEndpoint(headset, headset, settings, store), "Preserve speakers when Fractal is already default");
Check(!CoreAudioController.TryRememberRestoreEndpoint(null, headset, settings, store), "Preserve speakers when no default is available");
Check(!CoreAudioController.TryRememberRestoreEndpoint(speaker with { State = DeviceState.Unplugged }, headset, settings, store), "Reject an unavailable default");
Check(!CoreAudioController.TryRememberRestoreEndpoint(secondSpeaker, headset, settings, store), "Avoid writing an unchanged preference");
Check(!CoreAudioController.TryRememberRestoreEndpoint(headset, null, settings, store), "Initial Off capture rejects Fractal by configured name hint");
Check(File.ReadAllText(store.Path) == before, "Skipped captures leave persisted settings untouched");
CheckSaved(secondSpeaker, "Headset/no-default cases preserve previous output across reload");

settings.HeadsetEndpointId = "configured-headset-id";
var renamedHeadset = headset with { Id = settings.HeadsetEndpointId, FriendlyName = "Renamed output" };
Check(!CoreAudioController.TryRememberRestoreEndpoint(renamedHeadset, null, settings, store), "Configured headset ID blocks capture even after a rename");
settings.HeadsetEndpointId = null;
Check(!CoreAudioController.TryRememberRestoreEndpoint(headset with { FriendlyName = "Renamed output" }, headset, settings, store), "Resolved headset ID blocks capture independently of name");

var freshStore = new AppSettingsStore(Path.Combine(directory, "fresh-config.json"));
var fresh = new AppSettings();
Check(!CoreAudioController.TryRememberRestoreEndpoint(headset, null, fresh, freshStore) && !File.Exists(freshStore.Path), "First launch with Fractal selected does not save it as a speaker");
Check(CoreAudioController.TryRememberRestoreEndpoint(speaker, null, fresh, freshStore), "First launch can capture a non-Fractal default");
var renamedSpeaker = secondSpeaker with { FriendlyName = "Renamed Desktop Speakers" };
Check(CoreAudioController.TryRememberRestoreEndpoint(renamedSpeaker, headset, settings, store), "Refresh the name when the speaker is renamed");
CheckSaved(renamedSpeaker, "Renamed speaker persists correctly");
Check(store.Load().PollIntervalMs == 1700 && store.Load().DebounceMs == 650, "Capture preserves unrelated timing settings");

var startupStore = new AppSettingsStore(Path.Combine(directory, "startup-config.json"));
var startupSettings = new AppSettings { RestoreEndpointId = "stale-startup-id", RestoreEndpointNameHint = speaker.FriendlyName };
startupStore.Save(startupSettings);
Check(CoreAudioController.TryRememberRestoreEndpoint(speaker, null, startupSettings, startupStore), "Startup replaces an existing stale ID with the current speaker before any headset cycle");
Check(startupStore.Load().RestoreEndpointId == speaker.Id, "Startup refresh persists the selected speaker ID");
var startupContents = File.ReadAllText(startupStore.Path);
Check(!CoreAudioController.TryRememberRestoreEndpoint(headset, null, startupSettings, startupStore), "Startup with Fractal selected preserves the remembered speaker");
Check(File.ReadAllText(startupStore.Path) == startupContents, "Startup with Fractal leaves the speaker settings untouched");

var fastSettings = new AppSettings();
Check(fastSettings.PollIntervalMs == 500, "New installs poll with a 500 ms delay");
Check(fastSettings.DebounceMs == 500 && fastSettings.HidReadTimeoutMs == 500, "Faster polling preserves debounce and read-timeout defaults");
var start = DateTimeOffset.UnixEpoch;
var tracker = new DebouncedStateTracker(TimeSpan.FromMilliseconds(fastSettings.DebounceMs));
Check(!tracker.Update(HeadsetState.On, start, out _), "First On observation does not switch immediately");
Check(!tracker.Update(HeadsetState.On, start.AddMilliseconds(250), out _), "On remains pending before debounce expires");
Check(tracker.Update(HeadsetState.On, start.AddMilliseconds(500), out var stable) && stable == HeadsetState.On, "Sustained On confirms after 500 ms with fast polling");
Check(!tracker.Update(HeadsetState.On, start.AddMilliseconds(750), out _), "Unchanged On does not repeat the transition");
Check(!tracker.Update(HeadsetState.Off, start.AddMilliseconds(1000), out _), "Brief Off observation does not switch immediately");
Check(!tracker.Update(HeadsetState.On, start.AddMilliseconds(1250), out _) && tracker.StableState == HeadsetState.On, "A one-poll Off blip leaves the stable state On");
Check(!tracker.Update(HeadsetState.Off, start.AddMilliseconds(1500), out _), "New Off candidate starts a fresh debounce period");
Check(!tracker.Update(HeadsetState.Off, start.AddMilliseconds(1750), out _), "Off remains pending before debounce expires");
Check(tracker.Update(HeadsetState.Off, start.AddMilliseconds(2000), out stable) && stable == HeadsetState.Off, "Sustained Off confirms after 500 ms with fast polling");
Check(!tracker.Update(HeadsetState.Unknown, start.AddMilliseconds(2250), out _) && tracker.StableState == HeadsetState.Off, "Unknown does not cause a transition");
Console.WriteLine("All preference and timing regression checks passed. No live audio or user settings were accessed.");

void CheckSaved(AudioEndpoint endpoint, string name)
{
    var saved = store.Load();
    Check(saved.RestoreEndpointId == endpoint.Id && saved.RestoreEndpointNameHint == endpoint.FriendlyName, name);
}

static void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
}
