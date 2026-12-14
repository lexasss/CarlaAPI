using Python.Runtime;

namespace Carla.API;

internal class OpendriveGenerationParameters : PythonObject
{
    public OpendriveGenerationParameters(PyObject pythonObject) : base(pythonObject) { }
    public OpendriveGenerationParameters() : base(Create("OpendriveGenerationParameters")) { }

    public double VertexDistance => GetProperty<double>("vertex_distance");
    public double MaxRoadLength => GetProperty<double>("max_road_length");
    public double WallHeight => GetProperty<double>("wall_height");
    public double AdditionalWidth => GetProperty<double>("additional_width");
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
    public double OffsetX => GetProperty<double>("offset_x");
    public double OffsetY => GetProperty<double>("offset_y");
    public double DefaultLaneWidth => GetProperty<double>("default_lane_width");
    public double ElevationLayerHeight => GetProperty<double>("elevation_layer_height");
    public bool CenterMap => GetProperty<bool>("center_map");
    public string ProjString => GetProperty<string>("proj_string") ?? string.Empty;
    public bool GenerateTrafficLights => GetProperty<bool>("generate_traffic_lights");
    public bool AllJunctionsWithTrafficLights => GetProperty<bool>("all_junctions_with_traffic_lights");

    public void SetOsmWayTypes(IEnumerable<string> wayTypes) =>
        Invoke("set_osm_way_types", wayTypes);
    public void SetTrafficLightExcludedWayTypes(IEnumerable<string> wayTypes) =>
        Invoke("set_traffic_light_excluded_way_types", wayTypes);
}
