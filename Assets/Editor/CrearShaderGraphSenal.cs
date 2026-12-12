using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Genera el Shader Graph URP Lit para las señales de salida (SG_SenalSalida.shadergraph)
// con _ColorEstado y _Parpadeo conectados a BaseColor y Emission, y lo asigna a Mat_SenalEmergencia.mat.
public static class CrearShaderGraphSenal
{
    [MenuItem("FICCT/Crear Shader Graph Señal de Salida")]
    public static void Crear()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Shaders"))
        {
            AssetDatabase.CreateFolder("Assets", "Shaders");
        }

        Assembly sgAsm = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "Unity.ShaderGraph.Editor");
        Assembly urpAsm = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "Unity.RenderPipelines.Universal.Editor");

        if (sgAsm == null || urpAsm == null)
        {
            Debug.LogError("No se encontraron los ensamblados de ShaderGraph o URP.");
            return;
        }

        Type tGraphData = sgAsm.GetType("UnityEditor.ShaderGraph.GraphData");
        Type tTarget = sgAsm.GetType("UnityEditor.ShaderGraph.Target");
        Type tUniversalTarget = urpAsm.GetType("UnityEditor.Rendering.Universal.ShaderGraph.UniversalTarget");
        Type tUniversalLitSubTarget = urpAsm.GetType("UnityEditor.Rendering.Universal.ShaderGraph.UniversalLitSubTarget");
        Type tBlockFieldDescriptor = sgAsm.GetType("UnityEditor.ShaderGraph.BlockFieldDescriptor");
        Type tVertexDesc = sgAsm.GetType("UnityEditor.ShaderGraph.BlockFields+VertexDescription");
        Type tSurfaceDesc = sgAsm.GetType("UnityEditor.ShaderGraph.BlockFields+SurfaceDescription");
        Type tCategoryData = sgAsm.GetType("UnityEditor.ShaderGraph.CategoryData");
        Type tFileUtilities = sgAsm.GetType("UnityEditor.ShaderGraph.FileUtilities");

        object graph = Activator.CreateInstance(tGraphData);
        tGraphData.GetMethod("AddContexts", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            ?.Invoke(graph, null);

        object target = Activator.CreateInstance(tUniversalTarget);
        tUniversalTarget.GetMethod("TrySetActiveSubTarget", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            ?.Invoke(target, new object[] { tUniversalLitSubTarget });

        Array targets = Array.CreateInstance(tTarget, 1);
        targets.SetValue(target, 0);

        Array blocks = Array.CreateInstance(tBlockFieldDescriptor, 6);
        blocks.SetValue(tVertexDesc.GetField("Position").GetValue(null), 0);
        blocks.SetValue(tVertexDesc.GetField("Normal").GetValue(null), 1);
        blocks.SetValue(tVertexDesc.GetField("Tangent").GetValue(null), 2);
        blocks.SetValue(tSurfaceDesc.GetField("BaseColor").GetValue(null), 3);
        blocks.SetValue(tSurfaceDesc.GetField("Emission").GetValue(null), 4);
        blocks.SetValue(tSurfaceDesc.GetField("Smoothness").GetValue(null), 5);

        tGraphData.GetMethod("InitializeOutputs", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            ?.Invoke(graph, new object[] { targets, blocks });

        object defaultCat = tCategoryData.GetMethod("DefaultCategory", BindingFlags.Public | BindingFlags.Static)
            ?.Invoke(null, new object[] { null });
        tGraphData.GetMethod("AddCategory", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            ?.Invoke(graph, new object[] { defaultCat });

        // Propiedades: _ColorEstado (Color) y _Parpadeo (Float)
        Type tColorProp = sgAsm.GetType("UnityEditor.ShaderGraph.Internal.ColorShaderProperty");
        Type tFloatProp = sgAsm.GetType("UnityEditor.ShaderGraph.Internal.Vector1ShaderProperty");

        BindingFlags anyInst = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        object propColor = Activator.CreateInstance(tColorProp, true);
        propColor.GetType().GetProperty("displayName", anyInst)?.SetValue(propColor, "ColorEstado");
        propColor.GetType().GetProperty("overrideReferenceName", anyInst)?.SetValue(propColor, "_ColorEstado");
        propColor.GetType().GetProperty("value", anyInst)?.SetValue(propColor, new Color(0.1f, 0.85f, 0.25f, 1f));

        object propParpadeo = Activator.CreateInstance(tFloatProp, true);
        propParpadeo.GetType().GetProperty("displayName", anyInst)?.SetValue(propParpadeo, "Parpadeo");
        propParpadeo.GetType().GetProperty("overrideReferenceName", anyInst)?.SetValue(propParpadeo, "_Parpadeo");
        propParpadeo.GetType().GetProperty("value", anyInst)?.SetValue(propParpadeo, 0f);

        MethodInfo addInput = tGraphData.GetMethod("AddGraphInput", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        addInput?.Invoke(graph, new object[] { propColor, -1 });
        addInput?.Invoke(graph, new object[] { propParpadeo, -1 });

        // Nodos: PropertyNode(Color), PropertyNode(Parpadeo), Time, Sine, Remap, Lerp, Multiply
        Type tPropNode = sgAsm.GetType("UnityEditor.ShaderGraph.PropertyNode");
        Type tTimeNode = sgAsm.GetType("UnityEditor.ShaderGraph.TimeNode");
        Type tSineNode = sgAsm.GetType("UnityEditor.ShaderGraph.SineNode");
        Type tRemapNode = sgAsm.GetType("UnityEditor.ShaderGraph.RemapNode");
        Type tLerpNode = sgAsm.GetType("UnityEditor.ShaderGraph.LerpNode");
        Type tMultiplyNode = sgAsm.GetType("UnityEditor.ShaderGraph.MultiplyNode");
        Type tAbstractNode = sgAsm.GetType("UnityEditor.ShaderGraph.AbstractMaterialNode");

        MethodInfo addNode = tGraphData.GetMethod("AddNode", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        MethodInfo connect = tGraphData.GetMethod("Connect", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        object nColor = Activator.CreateInstance(tPropNode);
        tPropNode.GetProperty("property")?.SetValue(nColor, propColor);
        object nParpadeo = Activator.CreateInstance(tPropNode);
        tPropNode.GetProperty("property")?.SetValue(nParpadeo, propParpadeo);

        object nTime = Activator.CreateInstance(tTimeNode);
        object nSine = Activator.CreateInstance(tSineNode);
        object nRemap = Activator.CreateInstance(tRemapNode);
        object nLerp = Activator.CreateInstance(tLerpNode);
        object nMul = Activator.CreateInstance(tMultiplyNode);

        foreach (object n in new[] { nColor, nParpadeo, nTime, nSine, nRemap, nLerp, nMul })
        {
            addNode?.Invoke(graph, new object[] { n, true });
        }

        // Configurar Remap (-1..1 -> 0.25..1) y Lerp (A=1, B=Remap, T=Parpadeo)
        SetSlotDefaultVector2(tAbstractNode, nRemap, 1, new Vector2(-1f, 1f));
        SetSlotDefaultVector2(tAbstractNode, nRemap, 2, new Vector2(0.25f, 1f));
        SetSlotDefaultVector4(tAbstractNode, nLerp, 0, Vector4.one);

        // Conectar: Time(0:Time) -> Sine(0:In) -> Remap(0:In) -> Lerp(1:B)
        Conectar(graph, connect, tAbstractNode, nTime, 0, nSine, 0);
        Conectar(graph, connect, tAbstractNode, nSine, 0, nRemap, 0);
        Conectar(graph, connect, tAbstractNode, nRemap, 3, nLerp, 1);
        Conectar(graph, connect, tAbstractNode, nParpadeo, 0, nLerp, 2);

        // Multiply: ColorEstado(0) * Lerp(3) -> BaseColor y Emission
        Conectar(graph, connect, tAbstractNode, nColor, 0, nMul, 0);
        Conectar(graph, connect, tAbstractNode, nLerp, 3, nMul, 1);

        // Conectar ColorEstado directamente a BaseColor y Emission (el script SenalSalida controla el color y parpadeo)
        MethodInfo getNodes = tGraphData.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "GetNodes" && m.IsGenericMethodDefinition)
            ?.MakeGenericMethod(tAbstractNode);
        var nodes = (System.Collections.IEnumerable)getNodes.Invoke(graph, null);
        foreach (object n in nodes)
        {
            if (n.GetType().Name == "BlockNode")
            {
                object desc = n.GetType().GetProperty("descriptor")?.GetValue(n);
                string name = desc?.GetType().GetProperty("name")?.GetValue(desc)?.ToString();
                if (name == "BaseColor" || name == "Emission")
                {
                    Conectar(graph, connect, tAbstractNode, nColor, 0, n, 0);
                }
            }
        }

        tGraphData.GetProperty("path")?.SetValue(graph, "Shader Graphs");
        string ruta = "Assets/Shaders/SG_SenalSalida.shadergraph";
        tFileUtilities.GetMethod("WriteShaderGraphToDisk", BindingFlags.Public | BindingFlags.Static)
            ?.Invoke(null, new object[] { ruta, graph });

        AssetDatabase.Refresh();

        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(ruta);
        Material matSenal = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Mat_SenalEmergencia.mat");
        if (shader != null && matSenal != null)
        {
            matSenal.shader = shader;
            matSenal.SetColor("_ColorEstado", new Color(0.1f, 0.85f, 0.25f, 1f));
            matSenal.SetFloat("_Parpadeo", 0f);
            EditorUtility.SetDirty(matSenal);
            AssetDatabase.SaveAssets();
            Debug.Log("¡Shader Graph SG_SenalSalida.shadergraph creado y asignado a Mat_SenalEmergencia.mat!");
        }
        else
        {
            Debug.LogWarning($"Shader={(shader != null)} Mat={(matSenal != null)}");
        }
    }

    static object GetSlotRef(Type tAbstractNode, object node, int slotId)
    {
        MethodInfo findSlot = tAbstractNode.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "FindSlot" && !m.IsGenericMethod && m.GetParameters().Length == 1);
        object slot = findSlot?.Invoke(node, new object[] { slotId });
        return slot?.GetType().GetProperty("slotReference")?.GetValue(slot);
    }

    static void Conectar(object graph, MethodInfo connect, Type tAbstractNode, object fromNode, int fromSlot, object toNode, int toSlot)
    {
        object r1 = GetSlotRef(tAbstractNode, fromNode, fromSlot);
        object r2 = GetSlotRef(tAbstractNode, toNode, toSlot);
        if (r1 != null && r2 != null)
        {
            connect?.Invoke(graph, new object[] { r1, r2 });
        }
    }

    static void SetSlotDefaultVector2(Type tAbstractNode, object node, int slotId, Vector2 val)
    {
        MethodInfo findSlot = tAbstractNode.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "FindSlot" && !m.IsGenericMethod && m.GetParameters().Length == 1);
        object slot = findSlot?.Invoke(node, new object[] { slotId });
        slot?.GetType().GetProperty("value")?.SetValue(slot, val);
    }

    static void SetSlotDefaultVector4(Type tAbstractNode, object node, int slotId, Vector4 val)
    {
        MethodInfo findSlot = tAbstractNode.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .FirstOrDefault(m => m.Name == "FindSlot" && !m.IsGenericMethod && m.GetParameters().Length == 1);
        object slot = findSlot?.Invoke(node, new object[] { slotId });
        slot?.GetType().GetProperty("value")?.SetValue(slot, val);
    }
}

