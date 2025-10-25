/*using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RenderingOutlines : ScriptableRendererFeature
{
    [SerializeField] private LayerMask outlinesLayerMask;
    
    [Serializable]
    private class ViewSpaceNormalsTextureSettings
    {
        public RenderTextureFormat colorFormat = RenderTextureFormat.Default;
        public int depthBufferBits = 24;
        public FilterMode filterMode = FilterMode.Bilinear;
        public Color backgroundColor = Color.black;
        public LayerMask outlineLayerMask;
    }
    private class ViewSpaceNormalsTexturePass : ScriptableRenderPass
    {
        private ViewSpaceNormalsTextureSettings _settings;
        private readonly RTHandle _normalRtHandle;
        private readonly List<ShaderTagId> _shaderTagIdList;
        private readonly Material _normalsMaterial;
        private FilteringSettings _filteringSettings;
        public ViewSpaceNormalsTexturePass(RenderPassEvent evt, LayerMask outlinesLayerMask, ViewSpaceNormalsTextureSettings settings)
        {
            this.renderPassEvent = evt;
            _shaderTagIdList = new List<ShaderTagId>
            {
                new ShaderTagId("UniversalForward"),
                new ShaderTagId("UniversalForwardOnly"),
                new ShaderTagId("SRPDefaultUnlit"),
                new ShaderTagId("LightweightForward"),
            };
            _normalsMaterial = new Material(Shader.Find("Hidden/ViewSpaceNormalsShader"));
            _filteringSettings = new FilteringSettings(RenderQueueRange.opaque, outlinesLayerMask);
        }

        public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
        {
            base.Configure(cmd, cameraTextureDescriptor);
            RenderTextureDescriptor normalsDescriptor = cameraTextureDescriptor;
            normalsDescriptor.colorFormat =  _settings.colorFormat;
            normalsDescriptor.depthBufferBits =  _settings.depthBufferBits;
            cmd.GetTemporaryRT(_normalRtHandle.GetInstanceID(), normalsDescriptor, _settings.filterMode);
            ConfigureTarget(_normalRtHandle.nameID);
            ConfigureClear(ClearFlag.All, _settings.backgroundColor);
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if(!_normalsMaterial)
                return;
            
            CommandBuffer cmd = CommandBufferPool.Get();
            using (new ProfilingScope(cmd, new ProfilingSampler("ScreenViewSpaceNormalsTextureCreation")))
            {
                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                DrawingSettings drawSettings = CreateDrawingSettings
                    (_shaderTagIdList, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
                drawSettings.overrideMaterial = _normalsMaterial;
                FilteringSettings filteringSettings = _filteringSettings;
                context.DrawRenderers(renderingData.cullResults, ref drawSettings, ref filteringSettings);
                context.DrawRenderers(renderingData.cullResults, ref drawSettings, ref _filteringSettings);
            }
            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
        

        public override void OnCameraCleanup(CommandBuffer cmd)
        {
            base.OnCameraCleanup(cmd);
            cmd.ReleaseTemporaryRT(_normalRtHandle.GetInstanceID());
        }
    }
    private class ScreenSpaceOutlinesPass : ScriptableRenderPass
    {
        private RenderTargetIdentifier _cameraColorTarget;
        private RenderTargetIdentifier _tempBufferTarget;
        private int tempBufferTargetId = Shader.PropertyToID("_TempBufferTarget");
        
        private readonly Material _screenSpaceOutlinesMaterial;
        public ScreenSpaceOutlinesPass(RenderPassEvent evt)
        {
            this.renderPassEvent = evt;
            _screenSpaceOutlinesMaterial = new Material(Shader.Find("Hidden/OutlineShader"));
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            _cameraColorTarget = renderingData.cameraData.renderer.cameraColorTargetHandle;
            _tempBufferTarget = renderingData.cameraData.renderer.cameraColorTargetHandle;
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (!_screenSpaceOutlinesMaterial)
                return;
            CommandBuffer cmd = CommandBufferPool.Get();
            using (new ProfilingScope(cmd, new ProfilingSampler("ScreenSpaceOutlines")))
            {
                Blit(cmd, _cameraColorTarget, _cameraColorTarget);
                Blit(cmd, _tempBufferTarget, _cameraColorTarget, _screenSpaceOutlinesMaterial);
            }
            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public override void OnCameraCleanup(CommandBuffer cmd)
        {
            base.OnCameraCleanup(cmd);
            cmd.Release();
        }
    }
    
    [SerializeField] private ViewSpaceNormalsTextureSettings viewSpaceNormalsTextureSettings;
    [SerializeField] private RenderPassEvent renderPassEvent;
    
    private ViewSpaceNormalsTexturePass viewSpaceNormalsTexturePass;
    private ScreenSpaceOutlinesPass screenSpaceOutlinesPass;
    
    public override void Create()
    {
        viewSpaceNormalsTexturePass = new ViewSpaceNormalsTexturePass(renderPassEvent, outlinesLayerMask, viewSpaceNormalsTextureSettings);
        screenSpaceOutlinesPass = new ScreenSpaceOutlinesPass(renderPassEvent);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(viewSpaceNormalsTexturePass);
        renderer.EnqueuePass(screenSpaceOutlinesPass);
    }
}*/
