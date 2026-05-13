using AutoMapper;
using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Models;

namespace MoviesApi.AutoMapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<MovieDto, Movie>()
                 .ForMember(dest => dest.MovieActors, opt => opt.MapFrom(src => src.Actors.Select(a => new MovieActor
                 {
                     Actor = new Actor { Name = a.Name }, 
                     RoleType = a.RoleType
                 }).ToList()));
            CreateMap<ActorDto, Actor>();
            CreateMap<DirectorDto, Director>();
            CreateMap<GenreDto, Genre>();

            CreateMap<Movie, MovieResponse>()
            .ForMember(dest => dest.Actors, opt => opt.MapFrom(src => src.MovieActors.Select(ma => new ActorDto
            {
                Name = ma.Actor.Name,
                RoleType = ma.RoleType
            }).ToList()));
            CreateMap<Director, DirectorDto>();
            CreateMap<Genre, GenreDto>();

            CreateMap<MovieResponse, Movie>()
                 .ForMember(dest => dest.MovieActors, opt => opt.MapFrom(src => src.Actors.Select(a => new MovieActor
                 {
                     Actor = new Actor { Name = a.Name },
                     RoleType = a.RoleType
                 }).ToList()));
            CreateMap<ActorDto, Actor>();
            CreateMap<DirectorDto, Director>();
            CreateMap<GenreDto, Genre>();

        }
    }
}
