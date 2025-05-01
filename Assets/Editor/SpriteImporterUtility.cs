using UnityEditor;
using UnityEngine;

public class SpriteImporterUtility : EditorWindow
{
    private string targetFolder = "Assets/YourAssetFolder"; // 여기를 바꿔주세요

    [MenuItem("Tools/ 스프라이트 설정 일괄 변경")]
    public static void ShowWindow()
    {
        GetWindow<SpriteImporterUtility>("스프라이트 설정기");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("대상 폴더 경로", EditorStyles.boldLabel);
        targetFolder = EditorGUILayout.TextField(targetFolder);

        if (GUILayout.Button("설정 적용"))
        {
            ApplySettingsToAllSprites(targetFolder);
        }
    }

    private static void ApplySettingsToAllSprites(string folderPath)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folderPath });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

            if (importer != null)
            {
                bool changed = false;

                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    changed = true;
                }

                if (importer.spritePixelsPerUnit != 16)
                {
                    importer.spritePixelsPerUnit = 16;
                    changed = true;
                }

                if (importer.filterMode != FilterMode.Point)
                {
                    importer.filterMode = FilterMode.Point;
                    changed = true;
                }

                if (importer.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    changed = true;
                }

                if (changed)
                {
                    Debug.Log($"변경됨: {path}");
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }
        }

        EditorUtility.DisplayDialog("완료", "설정이 모든 스프라이트에 적용되었습니다!", "확인");
    }
}
