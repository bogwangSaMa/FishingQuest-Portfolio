#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Text;  // 추가

public class ScriptPackager
{
    [MenuItem("Tools/Export All Scripts to JSON")]
    public static void ExportAllScripts()
    {
        // 1) FishingScene 스크립트
        ExportScripts(
            rootPath: "Assets/0_Project/0_Scripts/FishingScene",
            outputPath: "Assets/ScriptExport/fishing_scripts.json"
        );
        // 2) DataScripts(SO) 스크립트
        ExportScripts(
            rootPath: "Assets/3_DataScripts",
            outputPath: "Assets/ScriptExport/data_scripts.json"
        );

        AssetDatabase.Refresh();
        Debug.Log("두 개의 JSON 파일로 내보내기가 완료되었습니다.");
    }

    private static void ExportScripts(string rootPath, string outputPath)
    {
        var files = Directory.GetFiles(rootPath, "*.cs", SearchOption.AllDirectories);

        var entries = new List<ScriptEntry>();
        var folderStructure = new Dictionary<string, List<string>>();

        foreach (var file in files)
        {
            string content = File.ReadAllText(file, Encoding.GetEncoding(949));
            string relativePath = file.Replace("\\", "/").Replace(Application.dataPath, "Assets");
            string folder = Path.GetDirectoryName(relativePath).Replace(rootPath, "").TrimStart('/', '\\');
            string name = Path.GetFileName(file);
            string summary = ExtractTopComment(content);

            if (!folderStructure.ContainsKey(folder))
                folderStructure[folder] = new List<string>();
            folderStructure[folder].Add(name);

            entries.Add(new ScriptEntry
            {
                Name = name,
                RelativePath = relativePath,
                Summary = summary,
                Content = content
            });
        }

        var exportData = new ScriptExportJson
        {
            RootPath = rootPath,
            FolderStructure = folderStructure,
            Scripts = entries
        };

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        var settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            StringEscapeHandling = StringEscapeHandling.Default
        };
        string json = JsonConvert.SerializeObject(exportData, settings);

        File.WriteAllText(outputPath, json, new UTF8Encoding(true));

        Debug.Log($"[{rootPath}] → JSON 저장 완료: {outputPath}");
    }

    private static string ExtractTopComment(string content)
    {
        var lines = content.Split('\n');
        var comments = new List<string>();
        foreach (var line in lines)
        {
            var t = line.Trim();
            if (t.StartsWith("//"))
                comments.Add(t.Substring(2).Trim());
            else if (comments.Count > 0)
                break;
        }
        return string.Join(" ", comments);
    }

    class ScriptExportJson
    {
        public string RootPath;
        public Dictionary<string, List<string>> FolderStructure;
        public List<ScriptEntry> Scripts;
    }

    class ScriptEntry
    {
        public string Name;
        public string RelativePath;
        public string Summary;
        public string Content;
    }
}

#endif
