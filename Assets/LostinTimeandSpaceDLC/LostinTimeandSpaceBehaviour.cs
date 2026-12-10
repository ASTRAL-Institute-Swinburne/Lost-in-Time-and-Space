// ============================================================
//  LostinTimeandSpaceBehaviour.cs  —  LostinTimeandSpaceDLC
// ============================================================
//  Example script on LostinTimeandSpaceContent in LostinTimeandSpaceScene. It exists to
//  show — and let you check — that wiring works. Replace or delete it.
//
//  Write plugin scripts as ordinary MonoBehaviours and set them
//  up in the Inspector as usual. They must live inside the
//  LostinTimeandSpaceDLC folder so they compile into LostinTimeandSpaceDLC.dll.
//  The bundle build strips them from your content, and the host
//  puts them back at load time with these fields restored:
//
//    tint           — a value field (Color)
//    targetRenderer — a reference to a component in your content
//
//  WIRING CHECK — how the cube looks on the wall:
//    orange  both fields restored: wiring works.
//    white   targetRenderer restored, tint NOT (white is the code
//            default below; orange is the value saved in the scene).
//    blue    this script wasn't re-added or targetRenderer wasn't
//            restored — the material's own colour shows.
//  In the editor the cube is blue until you press Play.
//  Check the host Console for [DLCWire] messages if it isn't orange.
//
//  Arrays, Lists and nested serializable classes are NOT restored
//  (the build warns about them). Initialise those in code.
// ============================================================

using UnityEngine;

public class LostinTimeandSpaceBehaviour : MonoBehaviour
{
    // Default is deliberately different from the value set in the scene
    // (orange), so a failed value restore shows up as a white cube.
    [Tooltip("Colour applied to Target Renderer at start.")]
    public Color tint = Color.white;

    [Tooltip("Renderer to tint. Assigned to Model under LostinTimeandSpaceContent.")]
    public Renderer targetRenderer;

    void Start()
    {
        if (targetRenderer == null) return;

        // A property block tints this instance without creating a
        // new material. _BaseColor is the URP Lit colour property.
        var block = new MaterialPropertyBlock();
        targetRenderer.GetPropertyBlock(block);
        block.SetColor("_BaseColor", tint);
        targetRenderer.SetPropertyBlock(block);
    }

    int _frames;
    void LateUpdate()
    {
        /*
        if (targetRenderer == null) return;
        var block = new MaterialPropertyBlock();
        targetRenderer.GetPropertyBlock(block);
        if (_frames++ < 3)
            Debug.Log($"[Tint] frame {Time.frameCount} hasBlock={targetRenderer.HasPropertyBlock()} " +
                      $"base={block.GetColor("_BaseColor")} mat={targetRenderer.sharedMaterial?.name} " +
                      $"shader={targetRenderer.sharedMaterial?.shader.name}");
        block.SetColor("_BaseColor", tint);
        targetRenderer.SetPropertyBlock(block);

        targetRenderer.enabled = true;
        targetRenderer.material.SetColor("_BaseColor", tint);
        */

        // here's what fixed it. Shader.Find finds the host-based shader rather than the plugin 
        // shader which hasn't come across.
        //targetRenderer.material.shader = Shader.Find("Universal Render Pipeline/Lit");
    }
}
