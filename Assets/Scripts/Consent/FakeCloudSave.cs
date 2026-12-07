using System.IO;
using UnityEngine;

// Stands in for Cloud Save. The "server" is a file on this computer, so it survives Stop and Play
// the way real cloud data survives a reinstall.
public class FakeCloudSave : MonoBehaviour
{
    public static string ServerFile => Path.Combine(Application.persistentDataPath, "fake-cloud-save.txt");

    public bool TryLoad(out int level)
    {
        level = 0;
        if (!File.Exists(ServerFile) || !int.TryParse(File.ReadAllText(ServerFile), out level))
            return false;
        NetworkLog.Send("CLOUD", $"load progress: level {level}, with player ID", true);
        return true;
    }

    public void Save(int level)
    {
        File.WriteAllText(ServerFile, level.ToString());
        NetworkLog.Send("CLOUD", $"save progress: level {level}, with player ID", true);
    }

    public void DeleteAll()
    {
        if (File.Exists(ServerFile))
            File.Delete(ServerFile);
        NetworkLog.Send("CLOUD", "delete all saved data for this player", false);
    }
}
