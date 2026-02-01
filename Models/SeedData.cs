using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "Spider-Man: Into the Spider-verse",
                    ReleaseDate = DateTime.Parse("2018-12-14"),
                    Genre = "Family",
                    Rating = "PG",
                    Price = 11.89M
                },
                new Movie
                {
                    Title = "Edge of Tomorrow ",
                    ReleaseDate = DateTime.Parse("2014-5-28"),
                    Genre = "Action",
                    Rating = "PG-13",
                    Price = 8.99M
                },
                new Movie
                {
                    Title = "Lord of the Rings: The Fellowship of the Ring",
                    ReleaseDate = DateTime.Parse("2001-12-19"),
                    Genre = "Fantasy",
                    Rating = "PG-13",
                    Price = 7.99M
                },
                new Movie
                {
                    Title = "The Lord of the Rings: The Return of the King",
                    ReleaseDate = DateTime.Parse("2003-12-17"),
                    Genre = "Fantasy",
                    Rating = "PG-13",
                    Price = 8.47M
                }
            );
            context.SaveChanges();
        }
    }
}