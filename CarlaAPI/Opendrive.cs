using Python.Runtime;

namespace CarlaAPI;

internal class OpendriveGenerationParameters : PythonObject
{
    public OpendriveGenerationParameters(PyObject pythonObject) : base(pythonObject) { }
    public OpendriveGenerationParameters() : base(Create("OpendriveGenerationParameters")) { }

    public float VertexDistance => GetProperty<float>("vertex_distance");
    public float MaxRoadLength => GetProperty<float>("max_road_length");
    public float WallHeight => GetProperty<float>("wall_height");
    public float AdditionalWidth => GetProperty<float>("additional_width");
    public bool SmoothJunctions => GetProperty<bool>("smooth_junctions");
    public bool EnableMeshVisibility => GetProperty<bool>("enable_mesh_visibility");
    public bool EnablePedestrianNavigation => GetProperty<bool>("enable_pedestrian_navigation");
}

internal class Osm2Odr : PythonObject
{
    public Osm2Odr(PyObject pythonObject) : base(pythonObject) { }
    public Osm2Odr() : base(Create("Osm2Odr")) { }

    public string Convert(string osmFile, Osm2OdrSettings settings) =>
        Invoke<string>("convert", osmFile, settings) ?? string.Empty;
}

internal class Osm2OdrSettings : PythonObject
{
    public Osm2OdrSettings(PyObject pythonObject) : base(pythonObject) { }
    public Osm2OdrSettings() : base(Create("Osm2OdrSettings")) { }

    public bool UseOffsets => GetProperty<bool>("use_offsets");
    public float OffsetX => GetProperty<float>("offset_x");
    public float OffsetY => GetProperty<float>("offset_y");
    public float DefaultLaneWidth => GetProperty<float>("default_lane_width");
    public float ElevationLayerHeight => GetProperty<float>("elevation_layer_height");
    public bool CenterMap => GetProperty<bool>("center_map");
    public string ProjString => GetProperty<string>("proj_string") ?? string.Empty;
    public bool GenerateTrafficLights => GetProperty<bool>("generate_traffic_lights");
    public bool AllJunctionsWithTrafficLights => GetProperty<bool>("all_junctions_with_traffic_lights");

    public void SetOsmWayTypes(IEnumerable<string> wayTypes) =>
        Invoke("set_osm_way_types", wayTypes);
    public void SetTrafficLightExcludedWayTypes(IEnumerable<string> wayTypes) =>
        Invoke("set_traffic_light_excluded_way_types", wayTypes);
}
