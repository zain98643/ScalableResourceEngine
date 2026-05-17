using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromMemory(
        new[]
        {
            new RouteConfig
            {
                RouteId = "catalog-route",
                ClusterId = "catalog-cluster",
                Match = new RouteMatch
                {
                    Path = "/catalog/{**catch-all}"
                },
                Transforms = new[]
                {
                    new Dictionary<string, string>
                    {
                        { "PathPattern", "/api/{**catch-all}" }
                    }
                }
            }
        },
        new[]
        {
            new ClusterConfig
            {
                ClusterId = "catalog-cluster",
                Destinations = new Dictionary<string, DestinationConfig>
                {
                    {
                        "catalog-destination",
                        new DestinationConfig
                        {
                            Address = "http://catalogservice:8080/"
                        }
                    }
                }
            }
        });

var app = builder.Build();

app.MapReverseProxy();

app.Run();