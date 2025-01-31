using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


[RequireComponent(typeof(Renderer))]
public class PaintableSurface : MonoBehaviour
{

    #region GLobal Variables

    [Header("Shader Settings")]
    [SerializeField] private const int textureSize = 1024;
    [SerializeField] private Shader paintShader;

    private CommandBuffer command;
    private Material paintedMaterial;
    private Texture originalTexture;
    private Renderer targetRenderer;


    private RenderTexture paintBuffer; // A "buffer" for the paint strokes to be drawn onto.
    private RenderTexture tempPaintBuffer; // Temporary "buffer" for double-buffering.

    #endregion


    void Awake()
    {

        // Create a reference for this objects renderer and original texture for later
        targetRenderer = gameObject.GetComponent<Renderer>();
        originalTexture = targetRenderer.material.GetTexture("_MainTex");

        // Initialize the primary "buffer".
        paintBuffer = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGB32);
        paintBuffer.Create();

        // Initialize the temp "buffer".
        tempPaintBuffer = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGB32);
        tempPaintBuffer.Create();

        // Copy the base texture to the buffers as a blank canvas.
        Graphics.Blit(originalTexture, paintBuffer);
        Graphics.Blit(originalTexture, tempPaintBuffer);

        // Creates objects needed later on
        paintedMaterial = new Material(paintShader);
        command = new CommandBuffer();

    }

    /// <summary>
    /// Paints onto a seperate material, but uses the texture returened from that material for painting
    /// </summary>
    /// <param name="uv"> The coordinate to be painted </param>
    /// <param name="size"> How large the brush is </param>
    /// <param name="color"> the colour of the paint </param>
    public void Paint(Vector3 uv, float size, Color color)
    {

        // Pass brush settings to target shader.
        paintedMaterial.SetTexture("_MainTex", paintBuffer);
        paintedMaterial.SetFloat("_BrushSize", size);
        paintedMaterial.SetColor("_PaintColor", color);
        paintedMaterial.SetVector("_PaintPos", uv);

        // Copy of the main buffer to a temp buffer.
        command.Blit(paintBuffer, tempPaintBuffer, paintedMaterial);
        // Blend the temp buffer with the main buffer and apply to the target material.
        command.Blit(tempPaintBuffer, paintBuffer, paintedMaterial);

        // Swaps the texture with the painted buffer
        targetRenderer.material.mainTexture = paintBuffer;

        // Execute blit commands and clears the command buffer
        Graphics.ExecuteCommandBuffer(command);
        command.Clear();

    }


    void UpdateMaterial()
    {
        if (targetRenderer != null && targetRenderer.material != null)
        {
            // Update the material texture.
            targetRenderer.material.SetTexture("_MainTex", paintBuffer);
        }
    }


    private void OnDisable()
    {
        // Delete "buffers".
        paintBuffer.Release();
        tempPaintBuffer.Release();
    }
}
