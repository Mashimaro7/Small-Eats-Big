using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GroundTextureGenerator),true)]
public class TextureGeneratorButton : Editor
{
public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        GroundTextureGenerator groundTextureGenerator = (GroundTextureGenerator)target;

        if(GUILayout.Button("Generate Texture"))
        {
            groundTextureGenerator.GenerateTerrain();
        }
    }
}
