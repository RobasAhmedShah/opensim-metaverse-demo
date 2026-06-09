using System.Drawing;
using OpenMetaverse;
using OpenSim.Data.SQLite;
using OpenSim.Framework;
using OpenSim.Region.Framework.Scenes;

const string RegionId = "11111111-2222-3333-4444-555555555555";
const string OwnerId = "6e439e1d-9e25-4b21-b576-5afe5005810e";
const string Prefix = "Codex Spawn";

Environment.CurrentDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "bin"));

UUID regionUuid = new UUID(RegionId);
UUID ownerUuid = new UUID(OwnerId);
var db = new SQLiteSimulationData("URI=file:OpenSim.db;UseUTF16Encoding=True");

List<Piece> pieces = new();

// Architectural shell: bright metaverse lobby with warm wood flooring.
Add("wide maple floor", 128, 128, 25.22f, 46, 34, 0.18f, 0.72f, 0.48f, 0.26f);
for (int i = 0; i < 16; i++)
{
    float y = 112.3f + i * 2.1f;
    float tint = i % 2 == 0 ? 0.78f : 0.66f;
    Add($"wood plank band {i}", 128, y, 25.36f, 45.5f, 0.85f, 0.045f, tint, 0.52f, 0.29f);
}

Add("white ceiling slab", 128, 128, 32.2f, 47, 35, 0.22f, 0.88f, 0.93f, 0.96f);
for (int x = 108; x <= 148; x += 10)
    Add($"ceiling beam x{x}", x, 128, 31.95f, 0.25f, 34, 0.28f, 0.72f, 0.80f, 0.88f);
for (int y = 113; y <= 143; y += 8)
    Add($"ceiling beam y{y}", 128, y, 31.93f, 47, 0.25f, 0.28f, 0.72f, 0.80f, 0.88f);

Add("left wood feature wall", 104.8f, 128, 28.7f, 0.45f, 34, 6.8f, 0.58f, 0.40f, 0.24f);
Add("back white wall", 128, 145, 28.7f, 47, 0.45f, 6.8f, 0.88f, 0.92f, 0.95f);
Add("right window wall frame", 151.2f, 128, 28.7f, 0.45f, 34, 6.8f, 0.84f, 0.89f, 0.93f);
Add("front low glass boundary", 128, 111, 27.2f, 47, 0.25f, 3.8f, 0.78f, 0.92f, 1.0f, 0.28f, true);
Add("blue base trim back", 128, 144.72f, 25.82f, 47, 0.35f, 0.38f, 0.13f, 0.25f, 0.34f);
Add("blue base trim left", 105.05f, 128, 25.82f, 0.35f, 34, 0.38f, 0.13f, 0.25f, 0.34f);
Add("blue base trim right", 150.95f, 128, 25.82f, 0.35f, 34, 0.38f, 0.13f, 0.25f, 0.34f);

// Window panels on right and back, matching the bright washed-out look.
for (int y = 116; y <= 140; y += 8)
{
    Add($"right glowing window lower {y}", 150.8f, y, 27.7f, 0.08f, 5.0f, 2.6f, 0.92f, 0.98f, 1.0f, 0.72f, true);
    Add($"right glowing window upper {y}", 150.8f, y, 30.25f, 0.08f, 5.0f, 2.1f, 0.92f, 0.98f, 1.0f, 0.72f, true);
}
for (int x = 113; x <= 139; x += 8)
    Add($"back window {x}", x, 144.75f, 29.0f, 4.8f, 0.08f, 3.7f, 0.92f, 0.98f, 1.0f, 0.62f, true);

// Large presentation / hologram stage on the right wall.
Add("black immersive presentation screen", 137.2f, 143.9f, 29.0f, 21.0f, 0.18f, 6.2f, 0.015f, 0.02f, 0.025f);
Add("screen platform", 137.2f, 141.2f, 25.74f, 22.5f, 5.2f, 0.28f, 0.10f, 0.18f, 0.24f);
Add("screen white logo reply", 128.4f, 143.65f, 31.2f, 3.2f, 0.08f, 0.55f, 0.92f, 0.98f, 1.0f);
Add("hologram cyan body", 133.7f, 143.45f, 29.0f, 5.5f, 0.10f, 3.8f, 0.0f, 0.85f, 1.0f, 0.62f, true);
Add("hologram blue blade", 131.0f, 143.35f, 28.1f, 2.4f, 0.10f, 2.2f, 0.0f, 0.28f, 1.0f, 0.55f, true);
Add("hologram green ring", 137.1f, 143.25f, 30.4f, 2.8f, 0.10f, 2.8f, 0.25f, 1.0f, 0.05f, 0.58f, true, ShapeKind.Cylinder);
Add("hologram magenta node", 138.6f, 143.15f, 31.7f, 0.8f, 0.10f, 0.8f, 1.0f, 0.0f, 0.88f, 0.75f, true, ShapeKind.Sphere);
Add("presenter silhouette body", 144.0f, 143.2f, 28.6f, 0.75f, 0.12f, 2.8f, 0.08f, 0.08f, 0.09f);
Add("presenter head", 144.0f, 143.12f, 30.35f, 0.62f, 0.12f, 0.62f, 0.72f, 0.52f, 0.38f, 1.0f, false, ShapeKind.Sphere);

// Lounge / living area.
Add("mint area rug", 130.5f, 119.8f, 25.52f, 16.5f, 7.2f, 0.08f, 0.72f, 0.94f, 0.86f, 0.72f, true);
Add("woven sofa base", 128.2f, 134.0f, 26.1f, 7.0f, 2.3f, 0.75f, 0.54f, 0.39f, 0.23f);
Add("woven sofa back", 128.2f, 135.1f, 27.0f, 7.0f, 0.42f, 1.55f, 0.50f, 0.36f, 0.22f);
Add("sofa cushion left", 126.0f, 133.2f, 26.65f, 2.0f, 1.5f, 0.35f, 0.86f, 0.88f, 0.86f);
Add("sofa cushion right", 130.4f, 133.2f, 26.65f, 2.0f, 1.5f, 0.35f, 0.86f, 0.88f, 0.86f);
Add("blue floor pouf", 119.3f, 132.3f, 25.95f, 1.6f, 1.6f, 0.65f, 0.03f, 0.55f, 0.80f, 1.0f, false, ShapeKind.Cylinder);
Add("green floor pouf", 148.2f, 118.2f, 25.9f, 1.7f, 1.7f, 0.55f, 0.32f, 0.78f, 0.12f, 1.0f, false, ShapeKind.Cylinder);

// Left shelving / media wall.
Add("media shelf back", 114.0f, 144.35f, 28.6f, 13.5f, 0.25f, 5.8f, 0.88f, 0.92f, 0.95f);
Add("dark monitor panel", 116.0f, 144.1f, 29.4f, 6.6f, 0.10f, 3.0f, 0.045f, 0.047f, 0.055f);
for (int i = 0; i < 4; i++)
{
    Add($"shelf horizontal {i}", 109.0f, 144.0f, 26.9f + i * 1.25f, 4.2f, 0.20f, 0.16f, 0.78f, 0.82f, 0.84f);
    Add($"book cluster {i}", 108.0f + i * 0.75f, 143.82f, 27.4f + (i % 2) * 1.25f, 0.45f, 0.18f, 0.75f, 0.08f + i * 0.15f, 0.26f, 0.58f);
}
Add("colorful wall art", 124.3f, 144.0f, 29.3f, 2.4f, 0.10f, 4.2f, 0.95f, 0.20f, 0.10f);
Add("wall art green stripe", 124.3f, 143.9f, 30.1f, 2.5f, 0.08f, 0.45f, 0.0f, 0.80f, 0.28f);
Add("wall art blue stripe", 124.3f, 143.85f, 28.4f, 2.5f, 0.08f, 0.45f, 0.05f, 0.32f, 0.95f);

// Cafe/work corner on the right.
Add("bar table", 146.5f, 112.8f, 26.5f, 7.5f, 2.2f, 0.25f, 0.60f, 0.45f, 0.24f);
Add("bar table left leg", 143.3f, 112.8f, 25.9f, 0.18f, 0.18f, 1.4f, 0.08f, 0.08f, 0.09f);
Add("bar table right leg", 149.6f, 112.8f, 25.9f, 0.18f, 0.18f, 1.4f, 0.08f, 0.08f, 0.09f);
for (int i = 0; i < 3; i++)
{
    float x = 139.5f + i * 3.6f;
    Add($"stool seat {i}", x, 117.3f, 26.75f, 1.25f, 1.25f, 0.25f, 0.66f, 0.50f, 0.30f, 1.0f, false, ShapeKind.Cylinder);
    Add($"stool leg {i}", x, 117.3f, 26.0f, 0.18f, 0.18f, 1.35f, 0.55f, 0.40f, 0.25f, 1.0f, false, ShapeKind.Cylinder);
}
Add("water cooler bottle", 150.0f, 121.0f, 27.4f, 1.25f, 1.25f, 1.6f, 0.22f, 0.52f, 0.85f, 0.48f, true, ShapeKind.Cylinder);
Add("water cooler base", 150.0f, 121.0f, 26.25f, 1.35f, 1.35f, 1.1f, 0.10f, 0.12f, 0.16f, 1.0f, false, ShapeKind.Cylinder);

// Soft rings/lights.
Add("ceiling ring light left", 113.0f, 136.0f, 31.6f, 3.0f, 3.0f, 0.12f, 0.92f, 0.97f, 1.0f, 0.42f, true, ShapeKind.Cylinder);
Add("ceiling ring light right", 145.5f, 141.0f, 31.6f, 3.4f, 3.4f, 0.12f, 0.92f, 0.97f, 1.0f, 0.42f, true, ShapeKind.Cylinder);

foreach (Piece piece in pieces)
{
    SceneObjectPart part = NewPart(piece);
    db.StoreObject(new SceneObjectGroup(part), regionUuid);
}

Console.WriteLine($"Added {pieces.Count} spawn-room prims to region {regionUuid}.");

void Add(
    string name,
    float x,
    float y,
    float z,
    float sx,
    float sy,
    float sz,
    float r,
    float g,
    float b,
    float alpha = 1,
    bool phantom = false,
    ShapeKind shape = ShapeKind.Box)
{
    pieces.Add(new Piece(name, x, y, z, sx, sy, sz, r, g, b, alpha, phantom, shape));
}

SceneObjectPart NewPart(Piece piece)
{
    PrimitiveBaseShape shape = piece.Shape switch
    {
        ShapeKind.Cylinder => PrimitiveBaseShape.CreateCylinder(),
        ShapeKind.Sphere => PrimitiveBaseShape.CreateSphere(),
        _ => PrimitiveBaseShape.Default,
    };
    Primitive.TextureEntry texture = shape.Textures;
    texture.DefaultTexture.RGBA = new Color4(piece.R, piece.G, piece.B, piece.Alpha);
    shape.Textures = texture;

    var part = new SceneObjectPart(ownerUuid, shape, new Vector3(piece.X, piece.Y, piece.Z), Quaternion.Identity, Vector3.Zero)
    {
        UUID = UUID.Random(),
        Name = $"{Prefix} - {piece.Name}",
        Description = "Image-inspired metaverse office spawn built by Codex",
        Scale = new Vector3(piece.ScaleX, piece.ScaleY, piece.ScaleZ),
        Material = 3,
        PhysicsShapeType = 0,
        Text = string.Empty,
        SitName = string.Empty,
        TouchName = string.Empty,
        Color = Color.FromArgb(
            (int)(Math.Clamp(piece.Alpha, 0f, 1f) * 255),
            (int)(Math.Clamp(piece.R, 0f, 1f) * 255),
            (int)(Math.Clamp(piece.G, 0f, 1f) * 255),
            (int)(Math.Clamp(piece.B, 0f, 1f) * 255))
    };

    if (piece.Phantom)
        part.AddFlag(PrimFlags.Phantom);

    return part;
}

readonly record struct Piece(
    string Name,
    float X,
    float Y,
    float Z,
    float ScaleX,
    float ScaleY,
    float ScaleZ,
    float R,
    float G,
    float B,
    float Alpha,
    bool Phantom,
    ShapeKind Shape);

enum ShapeKind
{
    Box,
    Cylinder,
    Sphere
}
