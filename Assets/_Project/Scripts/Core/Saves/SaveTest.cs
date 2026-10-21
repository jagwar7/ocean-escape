using UnityEngine;


public class SaveTest : MonoBehaviour {
    [System.Serializable]
    public class TestData{
        public int number = 20;
    }

    private const string key = "test";

    private void Start(){
        var data = SaveSystem.Load(key, new TestData());
        Debug.Log($"Save Test: data loaded: {data.number}");

        data.number += 10;
        SaveSystem.Save(key, data);
        Debug.Log($"Save Test: {data.number}");
    }
}