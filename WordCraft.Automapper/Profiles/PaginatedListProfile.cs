using AutoMapper;
using WordCraft.Extensions.Pagination;

namespace WordCraft.Automapper.Profiles;

/// <summary>
/// Represents a profile that configures the mapping of lists for AutoMapper.
/// </summary>
public class PaginatedListProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PaginatedListProfile"/> class and configures mappings.
    /// </summary>
    public PaginatedListProfile()
    {
        CreateMap(typeof(PaginatedList<>), typeof(PaginatedList<>)).ConvertUsing(typeof(PaginatedListToPaginatedListConverter<,>));
    }
}

/// <summary>
/// Defines a type converter that converts a PaginatedList of one type to a PaginatedList of another type.
/// </summary>
/// <typeparam name="TSource">The source type of the PaginatedList.</typeparam>
/// <typeparam name="TDestination">The destination type of the PaginatedList.</typeparam>
public class PaginatedListToPaginatedListConverter<TSource, TDestination> : ITypeConverter<PaginatedList<TSource>, PaginatedList<TDestination>>
{
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="PaginatedListToPaginatedListConverter{TSource, TDestination}"/> class.
    /// </summary>
    /// <param name="mapper">The IMapper instance for mapping types.</param>
    public PaginatedListToPaginatedListConverter(IMapper mapper)
    {
        _mapper = mapper;
    }

    /// <summary>
    /// Converts a PaginatedList of <typeparamref name="TSource"/> to a PaginatedList of <typeparamref name="TDestination"/>.
    /// </summary>
    /// <param name="source">The source PaginatedList to convert.</param>
    /// <param name="destination">The destination PaginatedList to populate.</param>
    /// <param name="context">The context under which the conversion takes place.</param>
    /// <returns>A PaginatedList of <typeparamref name="TDestination"/> with mapped items and retained pagination properties.</returns>
    public PaginatedList<TDestination> Convert(PaginatedList<TSource> source, PaginatedList<TDestination> destination, ResolutionContext context)
    {
        var mappedItems = _mapper.Map<List<TDestination>>(source.Items);
        return new PaginatedList<TDestination>(mappedItems, source.TotalCount, source.PageIndex, source.PageSize);
    }
}
