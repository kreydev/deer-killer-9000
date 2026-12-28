using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public abstract class Tickable {
    public abstract void Tick();
}

public static class Inventory {
    private static Dictionary<string, int> counters = new Dictionary<string, int>();
    private static Dictionary<string, Tickable> mappings = new Dictionary<string, Tickable>();

    public static string[] Counters() { return counters.Keys.ToArray(); }
    public static void Delta(string item, int amount) { counters[item] += amount; }
    public static void Clear(string item) { counters[item] = 0; }
    public static object Get(string item) { return counters[item]; }

    public static void Init() {
        Clear("deer");
        Clear("money");
    }
    
    public static void Tick() {
        foreach (var (counter, _) in counters) {
            try { mappings[counter].Tick(); }
            catch {}
        }
    }
}
