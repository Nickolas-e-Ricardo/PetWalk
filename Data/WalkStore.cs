using System.Text.Json;
namespace PetWalk.Data;
public record Walk(Guid Id, string Pet, string Caregiver, DateTime Date, int Minutes, bool Completed = false);
public static class WalkStore
{
 const string Key = "petwalk.agenda.v1";
 static List<Walk> Load()
 {
  var json = Preferences.Default.Get(Key, "");
  if (string.IsNullOrEmpty(json)) return [];
  try { return JsonSerializer.Deserialize<List<Walk>>(json) ?? []; }
  catch (JsonException) { return []; }
 }
 static void Save(List<Walk> walks) => Preferences.Default.Set(Key, JsonSerializer.Serialize(walks));
 public static IReadOnlyList<Walk> All => Load();
 public static void Add(Walk walk) { var all = Load(); all.Add(walk); Save(all); }
 public static void Remove(Guid id) { var all = Load(); all.RemoveAll(w => w.Id == id); Save(all); }
 public static void Complete(Guid id) { var all = Load(); var i = all.FindIndex(w => w.Id == id); if(i >= 0) all[i] = all[i] with { Completed = true }; Save(all); }
}
