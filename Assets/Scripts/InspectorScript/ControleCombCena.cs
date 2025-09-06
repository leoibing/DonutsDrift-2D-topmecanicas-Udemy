using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(CriacaoCirculos))]
public class ControleCombCena : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CriacaoCirculos meuCod = (CriacaoCirculos) target;
        if(GUILayout.Button("0.6"))
        {
            meuCod.AjustaValorEditor(0.6f);
        }
        if(GUILayout.Button("0.7"))
        {
            meuCod.AjustaValorEditor(0.7f);
        }

        if(GUILayout.Button("0.8"))
        {
            meuCod.AjustaValorEditor(0.8f);
        }

        if(GUILayout.Button("1.3"))
        {
            meuCod.AjustaValorEditor(1.3f);
        }
    }
}
