using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace MUUKIA
{
    /// <summary>
    /// Renderer Feature Fullscreen de Night Vision para Unity 6 URP (RenderGraph).
    /// Se inyecta únicamente cuando NightVisionRendererFeature.IsNightVisionEnabled es true (coste 0 ms apagado).
    /// </summary>
    public class NightVisionRendererFeature : ScriptableRendererFeature
    {
        public static bool IsNightVisionEnabled { get; set; }

        [Header("Configuración Night Vision")]
        [SerializeField] private RenderPassEvent injectionPoint = RenderPassEvent.AfterRenderingPostProcessing;
        [SerializeField] private Material nightVisionMaterial;
        [Tooltip("Referencia directa al shader para evitar stripping en build (sin usar Shader.Find en runtime).")]
        [SerializeField] private Shader nightVisionShader;

        private NightVisionRenderPass renderPass;

        public Material NightVisionMaterial
        {
            get => nightVisionMaterial;
            set => nightVisionMaterial = value;
        }

        public Shader NightVisionShader
        {
            get => nightVisionShader;
            set => nightVisionShader = value;
        }

        public override void Create()
        {
            renderPass = new NightVisionRenderPass
            {
                renderPassEvent = injectionPoint
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (!IsNightVisionEnabled || nightVisionMaterial == null)
            {
                return;
            }

            CameraType camType = renderingData.cameraData.cameraType;
            if (camType != CameraType.Game && camType != CameraType.SceneView)
            {
                return;
            }

            if (camType == CameraType.SceneView && !Application.isPlaying)
            {
                return;
            }

            renderPass.renderPassEvent = injectionPoint;
            renderPass.Setup(nightVisionMaterial);
            renderPass.requiresIntermediateTexture = true;
            renderer.EnqueuePass(renderPass);
        }

        private sealed class NightVisionRenderPass : ScriptableRenderPass
        {
            private const string PassName = "MUUKIA_NightVisionPass";
            private Material material;

            public void Setup(Material mat)
            {
                material = mat;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (material == null) return;

                UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
                if (resourceData.isActiveTargetBackBuffer) return;

                TextureHandle source = resourceData.activeColorTexture;
                if (!source.IsValid()) return;

                TextureDesc desc = renderGraph.GetTextureDesc(source);
                desc.name = "_NightVisionCameraColor";
                desc.clearBuffer = false;
                desc.msaaSamples = MSAASamples.None;

                TextureHandle destination = renderGraph.CreateTexture(desc);
                var blitParams = new RenderGraphUtils.BlitMaterialParameters(source, destination, material, 0);
                renderGraph.AddBlitPass(blitParams, passName: PassName);

                resourceData.cameraColor = destination;
            }
        }
    }
}
