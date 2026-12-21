namespace Carla.API;

#if CARLA_VERSION_14_OR_GREATER
public enum GBufferTextureID
{
    /// <summary>
    /// Final scene color
    /// </summary>
    SceneColor,
    /// <summary>
    /// Scene depth buffer
    /// </summary>
    SceneDepth,
    /// <summary>
    /// Scene stencil buffer
    /// </summary>
    SceneStencil,
    /// <summary>
    /// World-space normals and per-object data
    /// </summary>
    GBufferA,
    /// <summary>
    /// Metallic, specular and roughness
    /// </summary>
    GBufferB,
    /// <summary>
    /// Diffuse color and indirect irradiance
    /// </summary>
    GBufferC,
    /// <summary>
    /// Material-dependent data
    /// </summary>
    GBufferD,
    /// <summary>
    /// Precomputed shadow factors
    /// </summary>
    GBufferE,
    /// <summary>
    /// World-space tangent and anisotropy
    /// </summary>
    GBufferF,
    /// <summary>
    /// Screen-space object velocity
    /// </summary>
    Velocity,
    /// <summary>
    /// Screen-space ambient occlusion
    /// </summary>
    SSAO,
    /// <summary>
    /// Custom depth data
    /// </summary>
    CustomDepth,
    /// <summary>
    /// Custom stencil data
    /// </summary>
    CustomStencil,
}
#endif