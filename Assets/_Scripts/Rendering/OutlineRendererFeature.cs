/*using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;

public class OutlineRendererFeature : ScriptableRendererFeature
{
    public RenderPassEvent injectionPoint = RenderPassEvent.AfterRendering;
    public Material viewSpaceNormalsTextureMaterial;
    public ScriptableRenderPassInput requirements = ScriptableRenderPassInput.Depth;
    private ProfilingSampler m_Sampler;
    private static readonly int m_ViewSpaceNormalsID = Shader.PropertyToID("_ScreenViewSpaceNormals");
    private static MaterialPropertyBlock s_SharedPropertyBlock = null;
    
    public class ViewSpaceNormalsTexturePass : ScriptableRenderPass
    {
        private Material m_Material;
        private string m_PassName;
        private ProfilingSampler m_Sampler;
        
        private class PassData
        {
            internal Material material;
            internal TextureHandle depthTexture;
        }

        public ViewSpaceNormalsTexturePass(Material material, string name)
        {
            m_Material = material;
            m_PassName = name;
            m_Sampler ??= new ProfilingSampler(GetType().Name + "_" + name);
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            
            using (var builder = renderGraph.AddRasterRenderPass<PassData>(m_PassName + "_MainPass", out var passData, m_Sampler))
            {
                passData.depthTexture = resourceData.cameraDepthTexture;
                passData.material = m_Material;
                
                // Only use the depth texture as read-only
                builder.UseTexture(resourceData.cameraDepthTexture, AccessFlags.Read);
                builder.SetRenderAttachment(resourceData.activeColorTexture, 0, AccessFlags.Write);
                
                builder.SetRenderFunc((PassData data, RasterGraphContext ctx) =>
                {
                    ExecuteMainPass(ctx.cmd, data.material, data.depthTexture);
                });
            }
        } 
    }
    
    private static void ExecuteMainPass(RasterCommandBuffer cmd, Material material, TextureHandle depthTexture)
    {
        s_SharedPropertyBlock ??= new MaterialPropertyBlock();
        s_SharedPropertyBlock.Clear();
        
        // If your material needs the depth texture, you'll need to handle this differently
        // in RenderGraph context
        
        cmd.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3, 1, s_SharedPropertyBlock);
    }

    ViewSpaceNormalsTexturePass m_pass;

    public override void Create()
    {
        m_pass = new ViewSpaceNormalsTexturePass(viewSpaceNormalsTextureMaterial, name)
        {
            renderPassEvent = injectionPoint
        };
        m_pass.ConfigureInput(requirements);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(m_pass);
    }
}*/