using System.Drawing;
using OpenMetaverse;
using OpenSim.Data.SQLite;
using OpenSim.Framework;
using OpenSim.Region.Framework.Scenes;

const string RegionId = "11111111-2222-3333-4444-555555555555";
const string OwnerId = "6e439e1d-9e25-4b21-b576-5afe5005810e";
const string Prefix = "Codex Apartment";
const string ExperiencePrefix = "Codex Experience";

UUID regionUuid = new UUID(RegionId);
UUID ownerUuid = new UUID(OwnerId);

Environment.CurrentDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "bin"));

var db = new SQLiteSimulationData("URI=file:OpenSim.db;UseUTF16Encoding=True");

var pieces = new List<Piece>
{
    new("foundation floor", 128, 132, 25.35f, 18, 14, 0.35f, 0.56f, 0.50f, 0.40f),
    new("warm wood floor inset", 128, 132, 25.57f, 16.8f, 12.8f, 0.08f, 0.48f, 0.30f, 0.15f),
    new("back wall", 128, 139, 28.0f, 18, 0.35f, 5.2f, 0.92f, 0.88f, 0.78f),
    new("front wall left of entry", 122.15f, 125, 28.0f, 6.3f, 0.35f, 5.2f, 0.92f, 0.88f, 0.78f),
    new("front wall right of entry", 133.85f, 125, 28.0f, 6.3f, 0.35f, 5.2f, 0.92f, 0.88f, 0.78f),
    new("entry header", 128, 125, 30.05f, 3.4f, 0.35f, 1.1f, 0.92f, 0.88f, 0.78f),
    new("left wall rear", 119, 136.1f, 28.0f, 0.35f, 5.8f, 5.2f, 0.92f, 0.88f, 0.78f),
    new("left wall front", 119, 127.9f, 28.0f, 0.35f, 5.8f, 5.2f, 0.92f, 0.88f, 0.78f),
    new("right wall rear", 137, 136.1f, 28.0f, 0.35f, 5.8f, 5.2f, 0.92f, 0.88f, 0.78f),
    new("right wall front", 137, 127.9f, 28.0f, 0.35f, 5.8f, 5.2f, 0.92f, 0.88f, 0.78f),
    new("flat roof", 128, 132, 30.75f, 18.8f, 14.8f, 0.35f, 0.30f, 0.32f, 0.34f),
    new("roof trim front", 128, 124.65f, 30.95f, 19.3f, 0.35f, 0.55f, 0.12f, 0.12f, 0.13f),
    new("roof trim back", 128, 139.35f, 30.95f, 19.3f, 0.35f, 0.55f, 0.12f, 0.12f, 0.13f),
    new("roof trim left", 118.65f, 132, 30.95f, 0.35f, 14.8f, 0.55f, 0.12f, 0.12f, 0.13f),
    new("roof trim right", 137.35f, 132, 30.95f, 0.35f, 14.8f, 0.55f, 0.12f, 0.12f, 0.13f),
    new("left glass window", 118.78f, 132, 28.2f, 0.08f, 4.4f, 2.3f, 0.55f, 0.78f, 0.92f, 0.36f, true),
    new("right glass window", 137.22f, 132, 28.2f, 0.08f, 4.4f, 2.3f, 0.55f, 0.78f, 0.92f, 0.36f, true),
    new("back panoramic glass", 128, 139.22f, 28.4f, 8.8f, 0.08f, 2.5f, 0.55f, 0.78f, 0.92f, 0.32f, true),
    new("balcony deck", 128, 142.6f, 25.55f, 10.5f, 5.6f, 0.28f, 0.42f, 0.36f, 0.28f),
    new("balcony front rail", 128, 145.35f, 27.0f, 10.8f, 0.18f, 1.5f, 0.65f, 0.78f, 0.82f, 0.42f, true),
    new("balcony left rail", 122.65f, 142.6f, 27.0f, 0.18f, 5.5f, 1.5f, 0.65f, 0.78f, 0.82f, 0.42f, true),
    new("balcony right rail", 133.35f, 142.6f, 27.0f, 0.18f, 5.5f, 1.5f, 0.65f, 0.78f, 0.82f, 0.42f, true),
    new("sofa base", 123.3f, 136.2f, 26.0f, 4.2f, 1.25f, 0.55f, 0.18f, 0.22f, 0.30f),
    new("sofa back", 123.3f, 136.85f, 26.65f, 4.2f, 0.35f, 1.15f, 0.16f, 0.20f, 0.28f),
    new("coffee table", 128, 134.4f, 26.05f, 2.5f, 1.35f, 0.28f, 0.66f, 0.48f, 0.32f),
    new("kitchen island", 133.2f, 128.4f, 26.25f, 3.6f, 1.4f, 1.1f, 0.82f, 0.82f, 0.78f),
    new("bed platform", 132.2f, 136.0f, 26.0f, 4.2f, 2.9f, 0.45f, 0.12f, 0.16f, 0.22f),
    new("mattress", 132.2f, 136.0f, 26.35f, 4.0f, 2.7f, 0.35f, 0.92f, 0.90f, 0.84f),
    new("pillow left", 131.3f, 137.05f, 26.72f, 1.4f, 0.55f, 0.25f, 0.96f, 0.96f, 0.92f),
    new("pillow right", 133.1f, 137.05f, 26.72f, 1.4f, 0.55f, 0.25f, 0.96f, 0.96f, 0.92f),
    new("ceiling light warm", 128, 132, 30.35f, 1.1f, 1.1f, 0.12f, 1.0f, 0.78f, 0.38f),
    new("entry welcome mat", 128, 123.35f, 25.62f, 3.0f, 1.4f, 0.08f, 0.10f, 0.12f, 0.13f),
};

AddExperience(pieces);

foreach (Piece piece in pieces)
{
    SceneObjectPart part = NewPart(piece);
    var group = new SceneObjectGroup(part);
    db.StoreObject(group, regionUuid);
}

Console.WriteLine($"Added {pieces.Count} apartment prims to region {regionUuid}.");

void AddExperience(List<Piece> scene)
{
    // The visual ground deck sits slightly above the generated island terrain so
    // the roads and sidewalks stay smooth and walkable.
    scene.Add(new("landscaped residential island", 128, 132, 25.18f, 126, 96, 0.18f, 0.20f, 0.42f, 0.19f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("central boulevard asphalt", 128, 128, 25.34f, 116, 9.0f, 0.10f, 0.055f, 0.060f, 0.065f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("north avenue asphalt", 128, 144, 25.35f, 9.0f, 54, 0.10f, 0.055f, 0.060f, 0.065f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("duplex driveway", 155, 134, 25.38f, 7.5f, 28, 0.09f, 0.09f, 0.09f, 0.085f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("duplex mesh placement pad", 158, 151, 25.48f, 24, 17, 0.16f, 0.30f, 0.30f, 0.32f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("duplex pad outline front", 158, 142.35f, 25.64f, 24.4f, 0.22f, 0.18f, 0.95f, 0.72f, 0.22f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("duplex pad outline back", 158, 159.65f, 25.64f, 24.4f, 0.22f, 0.18f, 0.95f, 0.72f, 0.22f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("duplex pad outline left", 145.8f, 151, 25.64f, 0.22f, 17.5f, 0.18f, 0.95f, 0.72f, 0.22f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("duplex pad outline right", 170.2f, 151, 25.64f, 0.22f, 17.5f, 0.18f, 0.95f, 0.72f, 0.22f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("mesh upload sign", 158, 141, 27.2f, 9.5f, 0.25f, 2.5f, 0.08f, 0.09f, 0.10f, 1.0f, false, ExperiencePrefix, ShapeKind.Box, "Upload duplex.dae in Firestorm and place it on this pad"));

    foreach (float y in new[] { 122.2f, 133.8f })
        scene.Add(new($"boulevard sidewalk {y}", 128, y, 25.48f, 116, 2.0f, 0.10f, 0.58f, 0.58f, 0.55f, 1.0f, false, ExperiencePrefix));

    foreach (float x in new[] { 122.2f, 133.8f })
        scene.Add(new($"avenue sidewalk {x}", x, 144, 25.49f, 2.0f, 54, 0.10f, 0.58f, 0.58f, 0.55f, 1.0f, false, ExperiencePrefix));

    for (int x = 75; x <= 181; x += 10)
        scene.Add(new($"center lane dash {x}", x, 128, 25.53f, 4.2f, 0.22f, 0.055f, 1.0f, 0.88f, 0.32f, 1.0f, false, ExperiencePrefix));

    for (int y = 122; y <= 168; y += 10)
        scene.Add(new($"avenue lane dash {y}", 128, y, 25.54f, 0.22f, 4.2f, 0.055f, 1.0f, 0.88f, 0.32f, 1.0f, false, ExperiencePrefix));

    for (int i = 0; i < 8; i++)
    {
        float offset = -4.2f + i * 1.2f;
        scene.Add(new($"crosswalk stripe west {i}", 113.5f + offset, 128, 25.57f, 0.55f, 7.6f, 0.055f, 0.94f, 0.94f, 0.88f, 1.0f, false, ExperiencePrefix));
        scene.Add(new($"crosswalk stripe east {i}", 142.5f + offset, 128, 25.57f, 0.55f, 7.6f, 0.055f, 0.94f, 0.94f, 0.88f, 1.0f, false, ExperiencePrefix));
    }

    scene.Add(new("parking lot", 92, 148, 25.39f, 28, 18, 0.10f, 0.07f, 0.075f, 0.078f, 1.0f, false, ExperiencePrefix));
    for (int i = 0; i < 6; i++)
        scene.Add(new($"parking bay line {i}", 81 + i * 4.4f, 148, 25.55f, 0.18f, 15.5f, 0.045f, 0.96f, 0.96f, 0.86f, 1.0f, false, ExperiencePrefix));

    scene.Add(new("plaza paving", 102, 109, 25.42f, 32, 24, 0.10f, 0.50f, 0.47f, 0.42f, 1.0f, false, ExperiencePrefix));
    scene.Add(new("fountain basin", 102, 109, 25.85f, 5.8f, 5.8f, 0.65f, 0.18f, 0.24f, 0.30f, 1.0f, false, ExperiencePrefix, ShapeKind.Cylinder));
    scene.Add(new("fountain water", 102, 109, 26.25f, 5.2f, 5.2f, 0.18f, 0.24f, 0.58f, 0.92f, 0.55f, true, ExperiencePrefix, ShapeKind.Cylinder));
    scene.Add(new("fountain center jet", 102, 109, 27.25f, 0.45f, 0.45f, 2.0f, 0.55f, 0.78f, 0.95f, 0.55f, true, ExperiencePrefix, ShapeKind.Cylinder));

    foreach ((float x, float y) in new[] { (78f, 120f), (94f, 120f), (110f, 120f), (146f, 120f), (162f, 120f), (178f, 120f), (116f, 154f), (140f, 154f), (145f, 166f), (171f, 166f) })
        AddTree(scene, x, y);

    foreach ((float x, float y) in new[] { (82f, 123f), (104f, 123f), (152f, 123f), (174f, 123f), (123f, 139f), (133f, 139f), (123f, 160f), (133f, 160f), (148f, 139f), (168f, 139f) })
        AddStreetLight(scene, x, y);

    scene.Add(new("arrival plaza label", 128, 116, 27.1f, 13.0f, 0.25f, 2.0f, 0.08f, 0.09f, 0.11f, 1.0f, false, ExperiencePrefix, ShapeKind.Box, "Welcome to the Local Metaverse District"));
}

void AddStreetLight(List<Piece> scene, float x, float y)
{
    scene.Add(new($"streetlight pole {x}-{y}", x, y, 27.65f, 0.22f, 0.22f, 4.2f, 0.12f, 0.12f, 0.12f, 1.0f, false, ExperiencePrefix, ShapeKind.Cylinder));
    scene.Add(new($"streetlight glow {x}-{y}", x, y, 29.95f, 0.9f, 0.9f, 0.9f, 1.0f, 0.82f, 0.44f, 0.58f, true, ExperiencePrefix, ShapeKind.Sphere));
}

void AddTree(List<Piece> scene, float x, float y)
{
    scene.Add(new($"tree trunk {x}-{y}", x, y, 26.9f, 0.55f, 0.55f, 2.8f, 0.32f, 0.17f, 0.07f, 1.0f, false, ExperiencePrefix, ShapeKind.Cylinder));
    scene.Add(new($"tree canopy low {x}-{y}", x, y, 29.1f, 3.4f, 3.4f, 2.2f, 0.08f, 0.36f, 0.13f, 1.0f, false, ExperiencePrefix, ShapeKind.Sphere));
    scene.Add(new($"tree canopy high {x}-{y}", x, y, 30.35f, 2.5f, 2.5f, 1.7f, 0.10f, 0.46f, 0.18f, 1.0f, false, ExperiencePrefix, ShapeKind.Sphere));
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

    var part = new SceneObjectPart(
        ownerUuid,
        shape,
        new Vector3(piece.X, piece.Y, piece.Z),
        Quaternion.Identity,
        Vector3.Zero)
    {
        UUID = UUID.Random(),
        Name = $"{piece.Prefix} - {piece.Name}",
        Description = piece.Prefix == ExperiencePrefix ? "Metaverse district scenery generated by Codex" : "Walkable apartment generated by Codex",
        Scale = new Vector3(piece.ScaleX, piece.ScaleY, piece.ScaleZ),
        Material = 3,
        PhysicsShapeType = 0,
        SitName = string.Empty,
        TouchName = string.Empty,
        Text = piece.Text ?? string.Empty,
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
    float Alpha = 1.0f,
    bool Phantom = false,
    string Prefix = "Codex Apartment",
    ShapeKind Shape = ShapeKind.Box,
    string? Text = null);

enum ShapeKind
{
    Box,
    Cylinder,
    Sphere
}
