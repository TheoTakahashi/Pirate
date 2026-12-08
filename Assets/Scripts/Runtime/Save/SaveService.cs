using System;
using System.IO;
using UnityEngine;

namespace Game.Runtime.Save
{
    public class SaveService
    {
        const string FileName = "save.json";

        readonly string _path;
        readonly string _tempPath;

        public SaveData Data { get; private set; } = new();

        public SaveService()
        {
            _path = Path.Combine(Application.persistentDataPath, FileName);
            _tempPath = _path + ".tmp";
        }

        public void Load()
        {
            if (!File.Exists(_path))
            {
                Data = new();
                return;
            }

            try
            {
                var json = File.ReadAllText(_path);
                Data = JsonUtility.FromJson<SaveData>(json) ?? new();
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] 세이브 로드 실패, 새 세이브로 시작: {_path}\n{e}");
                Data = new();
            }
        }

        public void Save()
        {
            try
            {
                File.WriteAllText(_tempPath, JsonUtility.ToJson(Data, true));
                if (File.Exists(_path))
                    File.Replace(_tempPath, _path, null);
                else
                    File.Move(_tempPath, _path);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] 세이브 저장 실패: {_path}\n{e}");
            }
        }

        public void ResetAll()
        {
            Data = new();
            Save();
        }
    }
}
