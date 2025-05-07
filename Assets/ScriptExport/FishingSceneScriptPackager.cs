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
        // 1) 파일 수집
        var files = Directory.GetFiles(rootPath, "*.cs", SearchOption.AllDirectories);

        // 2) 데이터 구조 준비
        var entries = new List<ScriptEntry>();
        var folderStructure = new Dictionary<string, List<string>>();

        foreach (var file in files)
        {
            // 한글 깨짐 방지: CP949(949) 혹은 UTF8 필요에 따라 변경
            string content = File.ReadAllText(file, Encoding.GetEncoding(949));
            string relativePath = file
                .Replace("\\", "/")
                .Replace(Application.dataPath, "Assets");

            // 폴더 구조용 키: rootPath를 떼고 남은 상대 경로
            string folder = Path.GetDirectoryName(relativePath)
                .Replace(rootPath, "")
                .TrimStart('/', '\\');
            string name = Path.GetFileName(file);

            // 상단 주석 요약 추출 (FishingSceneScriptPackager.cs 참고) :contentReference[oaicite:0]{index=0}:contentReference[oaicite:1]{index=1}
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

        // 3) 직렬화 객체 생성
        var exportData = new ScriptExportJson
        {
            RootPath = rootPath,
            FolderStructure = folderStructure,
            Scripts = entries
        };

        // 4) 디렉토리 보장
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        // 5) JSON 직렬화 설정: 인덴트, 한글 유지 :contentReference[oaicite:2]{index=2}:contentReference[oaicite:3]{index=3}
        var settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            StringEscapeHandling = StringEscapeHandling.Default
        };
        string json = JsonConvert.SerializeObject(exportData, settings);

        // 6) UTF-8 BOM 포함 쓰기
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
