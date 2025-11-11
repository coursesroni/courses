using System;

namespace MindTraining.Api.Dtos.MenuItems;

public record MenuItemDto(
    Guid Id,
    string Slug,
    string TitleHe,
    string Href,
    string Location,
    bool IsExternal,
    int OrderIndex,
    bool IsEnabled);


