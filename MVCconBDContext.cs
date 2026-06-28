using Microsoft.EntityFrameworkCore;
using MVCconBD.Models;

public class MVCconBDContext(DbContextOptions<MVCconBDContext> options) : DbContext(options)
{
    public DbSet<Pelicula> Pelicula { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed de películas por género
        modelBuilder.Entity<Pelicula>().HasData(
            // Romance
            new Pelicula
            {
                Id = 1,
                Titulo = "Titanic",
                Anio = new DateTime(1997, 1, 1),
                Genero = "Romance",
                Recaudacion = 22000000000,
                Director = "James Cameron",
                Sinopsis = "Un romance épico entre dos pasajeros de diferentes clases sociales a bordo del Titanic.",
                Duracion = 194,
                Calificacion = 9.0m
            },
            new Pelicula
            {
                Id = 2,
                Titulo = "La Bella y la Bestia",
                Anio = new DateTime(1991, 11, 22),
                Genero = "Romance",
                Recaudacion = 425463489,
                Director = "Gary Trousdale, Kirk Wise",
                Sinopsis = "Un clásico cuento de hadas donde una joven valiente se enamora de una bestia encantada.",
                Duracion = 91,
                Calificacion = 8.3m
            },
            new Pelicula
            {
                Id = 3,
                Titulo = "Notting Hill",
                Anio = new DateTime(1999, 5, 28),
                Genero = "Romance",
                Recaudacion = 363889300,
                Director = "Roger Michell",
                Sinopsis = "Un librero común se enamora de una famosa actriz de cine en Londres.",
                Duracion = 124,
                Calificacion = 7.1m
            },
            // Acción
            new Pelicula
            {
                Id = 4,
                Titulo = "Terminator 2",
                Anio = new DateTime(1991, 7, 1),
                Genero = "Acción",
                Recaudacion = 520873854,
                Director = "James Cameron",
                Sinopsis = "Un cyborg del futuro viaja al pasado para proteger a un muchacho del destino apocalíptico.",
                Duracion = 137,
                Calificacion = 8.5m
            },
            new Pelicula
            {
                Id = 5,
                Titulo = "Die Hard",
                Anio = new DateTime(1988, 7, 15),
                Genero = "Acción",
                Recaudacion = 140707300,
                Director = "John McTiernan",
                Sinopsis = "Un policía debe salvar a su esposa y otros rehenes de terroristas en un rascacielos.",
                Duracion = 131,
                Calificacion = 8.3m
            },
            new Pelicula
            {
                Id = 6,
                Titulo = "Mad Max: Furia en la Carretera",
                Anio = new DateTime(2015, 5, 15),
                Genero = "Acción",
                Recaudacion = 378884760,
                Director = "George Miller",
                Sinopsis = "En un futuro post-apocalíptico, un hombre lucha por su supervivencia en el desierto.",
                Duracion = 120,
                Calificacion = 8.1m
            },
            // Drama
            new Pelicula
            {
                Id = 7,
                Titulo = "Forrest Gump",
                Anio = new DateTime(1994, 7, 6),
                Genero = "Drama",
                Recaudacion = 678226205,
                Director = "Robert Zemeckis",
                Sinopsis = "La vida de un hombre con discapacidad intelectual que, sin proponérselo, influye en varios eventos definitorios del siglo XX.",
                Duracion = 142,
                Calificacion = 8.8m
            },
            new Pelicula
            {
                Id = 8,
                Titulo = "La Lista de Schindler",
                Anio = new DateTime(1993, 12, 15),
                Genero = "Drama",
                Recaudacion = 321306993,
                Director = "Steven Spielberg",
                Sinopsis = "Basada en hechos reales, sobre un empresario que salva a ciudadanos judíos durante el Holocausto.",
                Duracion = 195,
                Calificacion = 9.0m
            },
            new Pelicula
            {
                Id = 9,
                Titulo = "El Pianista",
                Anio = new DateTime(2002, 9, 27),
                Genero = "Drama",
                Recaudacion = 120081623,
                Director = "Roman Polanski",
                Sinopsis = "Un pianista judío polaco lucha por sobrevivir durante la ocupación nazi en Varsovia.",
                Duracion = 150,
                Calificacion = 8.5m
            },
            // Ciencia Ficción
            new Pelicula
            {
                Id = 10,
                Titulo = "Matrix",
                Anio = new DateTime(1999, 3, 31),
                Genero = "Ciencia Ficción",
                Recaudacion = 467222728,
                Director = "Lana Wachowski, Lilly Wachowski",
                Sinopsis = "Un hacker descubre que la realidad es una simulación y se une a la resistencia contra máquinas conscientes.",
                Duracion = 136,
                Calificacion = 8.7m
            },
            new Pelicula
            {
                Id = 11,
                Titulo = "Inception",
                Anio = new DateTime(2010, 7, 16),
                Genero = "Ciencia Ficción",
                Recaudacion = 839289910,
                Director = "Christopher Nolan",
                Sinopsis = "Un ladrón especializado en tecnología de sueños es contratado para implantar ideas en la mente de alguien.",
                Duracion = 148,
                Calificacion = 8.8m
            },
            new Pelicula
            {
                Id = 12,
                Titulo = "Interestelar",
                Anio = new DateTime(2014, 11, 5),
                Genero = "Ciencia Ficción",
                Recaudacion = 731206154,
                Director = "Christopher Nolan",
                Sinopsis = "Un piloto y un equipo de exploradores viajan a través de un agujero de gusano en busca de un nuevo hogar para la humanidad.",
                Duracion = 169,
                Calificacion = 8.6m
            },
            // Comedia
            new Pelicula
            {
                Id = 13,
                Titulo = "Atrápame Si Puedes",
                Anio = new DateTime(2002, 12, 25),
                Genero = "Comedia",
                Recaudacion = 352116519,
                Director = "Steven Spielberg",
                Sinopsis = "Un estafador brillante es perseguido por un agente del FBI en una batalla de ingenio durante años.",
                Duracion = 141,
                Calificacion = 8.2m
            },
            new Pelicula
            {
                Id = 14,
                Titulo = "Son Como Niños",
                Anio = new DateTime(2010, 6, 25),
                Genero = "Comedia",
                Recaudacion = 271430189,
                Director = "Dennis Dugan",
                Sinopsis = "Cinco amigos de la infancia se reúnen después de treinta años para rendir homenaje a su antiguo entrenador de baloncesto, pasando un fin de semana salvaje junto a sus familias.",
                Duracion = 102,
                Calificacion = 6.0m
            },
            new Pelicula
            {
                Id = 15,
                Titulo = "La Pantera Rosa",
                Anio = new DateTime(1963, 12, 18),
                Genero = "Comedia",
                Recaudacion = 42444000,
                Director = "Blake Edwards",
                Sinopsis = "Un Inspetor de policía torpe intenta resolver el robo de un famoso diamante llamado La Pantera Rosa.",
                Duracion = 115,
                Calificacion = 7.5m
            },
            // Suspenso/Thriller
            new Pelicula
            {
                Id = 16,
                Titulo = "El Sexto Sentido",
                Anio = new DateTime(1999, 8, 6),
                Genero = "Suspenso",
                Recaudacion = 672806993,
                Director = "M. Night Shyamalan",
                Sinopsis = "Un niño que puede ver a los muertos busca ayuda de un psicólogo para comunicarse con los espíritus.",
                Duracion = 107,
                Calificacion = 8.2m
            },
            new Pelicula
            {
                Id = 17,
                Titulo = "Psicosis",
                Anio = new DateTime(1960, 12, 8),
                Genero = "Suspenso",
                Recaudacion = 32000000,
                Director = "Alfred Hitchcock",
                Sinopsis = "Una clásica película de suspenso sobre un motel aterrador y sus misterios oscuros.",
                Duracion = 109,
                Calificacion = 8.5m
            },
            new Pelicula
            {
                Id = 18,
                Titulo = "Se7en",
                Anio = new DateTime(1995, 9, 22),
                Genero = "Suspenso",
                Recaudacion = 327311859,
                Director = "David Fincher",
                Sinopsis = "Dos detectives persiguen a un asesino en serie que utiliza los siete pecados capitales como motivo de sus crímenes.",
                Duracion = 127,
                Calificacion = 8.6m
            },
            // Fantasía
            new Pelicula
            {
                Id = 19,
                Titulo = "El Señor de los Anillos: La Comunidad del Anillo",
                Anio = new DateTime(2001, 12, 19),
                Genero = "Fantasía",
                Recaudacion = 871516391,
                Director = "Peter Jackson",
                Sinopsis = "Un hobbit debe destruir un anillo todo-poderoso en la tierra de Mordor para salvar el mundo de la oscuridad.",
                Duracion = 178,
                Calificacion = 8.9m
            },
            new Pelicula
            {
                Id = 20,
                Titulo = "Harry Potter y la Piedra Filosofal",
                Anio = new DateTime(2001, 11, 16),
                Genero = "Fantasía",
                Recaudacion = 1027044677,
                Director = "Chris Columbus",
                Sinopsis = "Un joven descubre que es un mago y asiste a una escuela de magia donde enfrenta fuerzas oscuras.",
                Duracion = 152,
                Calificacion = 7.6m
            },
            new Pelicula
            {
                Id = 21,
                Titulo = "Avengers: Endgame",
                Anio = new DateTime(2019, 4, 26),
                Genero = "Fantasía",
                Recaudacion = 2798754989,
                Director = "Anthony Russo, Joe Russo",
                Sinopsis = "Los Vengadores se unen para revertir el chasquido de Thanos y salvar el universo.",
                Duracion = 181,
                Calificacion = 8.4m
            },
            // Animación
            new Pelicula
            {
                Id = 22,
                Titulo = "Toy Story",
                Anio = new DateTime(1995, 11, 22),
                Genero = "Animación",
                Recaudacion = 373554033,
                Director = "John Lasseter",
                Sinopsis = "Un vaquero de juguete y un astronauta deben escapar de un niño cruel y encontrar su camino a casa.",
                Duracion = 81,
                Calificacion = 8.3m
            },
            new Pelicula
            {
                Id = 23,
                Titulo = "Frozen",
                Anio = new DateTime(2013, 11, 27),
                Genero = "Animación",
                Recaudacion = 1290990695,
                Director = "Chris Buck, Jennifer Lee",
                Sinopsis = "Dos hermanas mágicas deben restaurar el verano a su reino helado y reparar su relación.",
                Duracion = 102,
                Calificacion = 7.4m
            },
            new Pelicula
            {
                Id = 24,
                Titulo = "Coco",
                Anio = new DateTime(2017, 11, 22),
                Genero = "Animación",
                Recaudacion = 807082196,
                Director = "Lee Unkrich, Adrian Molina",
                Sinopsis = "Un joven músico viaja al colorido y mágico Día de Muertos para descubrir los secretos de su familia.",
                Duracion = 105,
                Calificacion = 8.4m
            }
        );
    }
}
