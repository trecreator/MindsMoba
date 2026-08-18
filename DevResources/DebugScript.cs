using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.Gizmos;
using Stride.Graphics;
using Stride.Graphics.GeometricPrimitives;
using Stride.Rendering;
using Stride.Rendering.Materials;
using Stride.Rendering.Materials.ComputeColors;
using MindsMoba.Components.BaseComponents; // ajuste para o namespace real do seu SphereCollider

[GizmoComponent(typeof(ColliderView), isMainGizmo: false)]
public class SphereColliderGizmo : IEntityGizmo
{
    private ColliderView _component;
    private bool _selected, _enabled;
    private ModelComponent _model;
    private Material _material, _materialOnSelect;

    public bool IsEnabled
    {
        get => _enabled;
        set { _enabled = value; _model.Enabled = _enabled; }
    }

    public float SizeFactor { get; set; }

    public bool IsSelected
    {
        get => _selected;
        set
        {
            _selected = value;
            _model.Materials[0] = _selected ? _materialOnSelect : _material;
            _model.Enabled = _selected || _enabled;
        }
    }

    public SphereColliderGizmo(ColliderView component)
    {
        _component = component;
    }

    public bool HandlesComponentId(OpaqueComponentId pickedComponentId, out Entity? selection)
    {
        if (pickedComponentId.Match(_model))
        {
            selection = _component.Entity;
            return true;
        }
        selection = null;
        return false;
    }

    public void Initialize(IServiceRegistry services, Scene editorScene)
    {
        var graphicsDevice = services.GetSafeServiceAs<IGraphicsDeviceService>().GraphicsDevice;

        var sphere = GeometricPrimitive.Sphere.New(graphicsDevice);
        var vertexBuffer = sphere.VertexBuffer;
        var indexBuffer = sphere.IndexBuffer;
        var vertexBufferBinding = new VertexBufferBinding(vertexBuffer, new VertexPositionNormalTexture().GetLayout(), vertexBuffer.ElementCount);
        var indexBufferBinding = new IndexBufferBinding(indexBuffer, sphere.IsIndex32Bits, indexBuffer.ElementCount);

        _material = Material.New(graphicsDevice, new MaterialDescriptor
        {
            Attributes =
            {
                Emissive = new MaterialEmissiveMapFeature(new ComputeColor(new Color4(0.75f, 0.0f, 0.25f, 0.15f).ToColorSpace(graphicsDevice.ColorSpace))) { UseAlpha = true },
                Transparency = new MaterialTransparencyBlendFeature()
            },
        });
        _materialOnSelect = Material.New(graphicsDevice, new MaterialDescriptor
        {
            Attributes =
            {
                Emissive = new MaterialEmissiveMapFeature(new ComputeColor(new Color4(0.75f, 0.0f, 0.25f, 0.6f).ToColorSpace(graphicsDevice.ColorSpace))) { UseAlpha = true },
                Transparency = new MaterialTransparencyBlendFeature()
            },
        });

        _model = new ModelComponent
        {
            Model = new Model
            {
                (_selected ? _materialOnSelect : _material),
                new Mesh
                {
                    Draw = new MeshDraw
                    {
                        StartLocation = 0,
                        PrimitiveType = PrimitiveType.TriangleList,
                        VertexBuffers = new[] { vertexBufferBinding },
                        IndexBuffer = indexBufferBinding,
                        DrawCount = indexBuffer.ElementCount,
                    }
                }
            },
            RenderGroup = IEntityGizmo.PickingRenderGroup,
            Enabled = _selected || _enabled
        };

        var entity = new Entity($"{nameof(SphereColliderGizmo)} for {_component.Entity.Name}") { _model };
        entity.Transform.UseTRS = true; // deixamos TRS ligado pra poder mexer em Position/Scale separados
        entity.Scene = editorScene;

        vertexBuffer.DisposeBy(entity);
        indexBuffer.DisposeBy(entity);
    }

    public void Dispose()
    {
        _model.Entity.Scene = null;
        _model.Entity.Dispose();
    }

    public void Update()
    {
        // Posição visual segue a posição real da entidade dona do SphereCollider
        _model.Entity.Transform.Position = _component.Entity.Transform.WorldMatrix.TranslationVector;

        // A esfera geométrica do Stride nasce com raio 1 — escalamos pelo raio real do seu SphereCollider
        float raioVisual = _component.colliderRef.radius / 100f; // ajuste esse divisor conforme a escala do seu mundo
        _model.Entity.Transform.Scale = new Vector3(raioVisual);
    }
}

//AINDA NAO ENCONTREI UMA FORMA DE FAZER A PASTA DEVRESOURCES NAO SER INCLUIDA NA COMPILACAO. LEMBRAR DE PERGUNTAR NO FORUM, ANTES DE TENTAR MODIFIAR O .CSPROJ