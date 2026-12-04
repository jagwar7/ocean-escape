using System;
using System.IO;
using UnityEngine;


public static class SaveSystem{

    public static void Save<T>(string key, T data){
        try{
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetPath(key), json);
        }catch(Exception e){
            Debug.LogWarning($"SaveSystem: could not save '{key}', message: {e.Message}");
        }
    }

    public static T Load<T>(string key, T defaultValue){
        try{
            string path = GetPath(key);
            if(!File.Exists(path)) return defaultValue;

            string json = File.ReadAllText(path);
            T data = JsonUtility.FromJson<T>(json);
            return data != null ? data : defaultValue;
        }catch(Exception e){
            Debug.LogWarning($"SaveSystem: could not load '{key}', using default: {e.Message}");
            return defaultValue;
        }
    }


    public static bool HasSave(string key){
        return File.Exists(GetPath(key));
    }

    public static void Delete(string key){
        try
        {
            string path = GetPath(key);
            if(File.Exists(path)) File.Delete(path);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"SaveSystem: could not delete '{key}'. Error : {e.Message}");
        }
    }


    public static string GetPath(string key){
        return Path.Combine(Application.persistentDataPath, key+".json");
    }

    public static void DeleteAll()
    {
        try
        {
            string[] saveFiles = Directory.GetFiles(Application.persistentDataPath, "*.json");
            foreach (string file in saveFiles)
            {
                try
                {
                    File.Delete(file);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"SaveSystem: could not delete '{file}'. Error : {e.Message}");
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"SaveSystem: could not delete all saves. Error : {e.Message}");
        }
    }
}