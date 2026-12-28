using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Application.Common.Exceptions;
using RestaurantMenu.Application.Common.Interfaces;
using RestaurantMenu.Application.Menus.Dtos;

namespace RestaurantMenu.Application.Menus;

public class MenuService : IMenuService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IMapper _mapper;
    
    public MenuService(IApplicationDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }
    public async Task<List<MenuSummaryDto>> GetMenusAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Menus
            .Where(m=>m.IsActive)
            .OrderBy(m=> m.Id)
            .ProjectTo<MenuSummaryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }

    public async Task<MenuDetailsDto> GetMenuDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        var menu = await _dbContext.Menus
            .Where(m => m.IsActive && m.Id == id)
            .ProjectTo<MenuDetailsDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
        
        if (menu == null)
            throw new NotFoundException($"Menu with id {id} does not exist");

        return menu;
    }
}