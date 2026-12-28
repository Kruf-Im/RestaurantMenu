using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using RestaurantMenu.Application.Menus;

namespace RestaurantMenu.Tests;

public class MappingTests
{
    [Fact]
    public void AutoMapperConfiguration_IsValid()
    {
        var config = new MapperConfiguration(cfg=>
            cfg.AddMaps(typeof(MenuProfile).Assembly), NullLoggerFactory.Instance);
        config.AssertConfigurationIsValid();
    }
}