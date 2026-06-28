using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MVCconBD.Migrations
{
    /// <inheritdoc />
    public partial class SeedMovies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Pelicula",
                columns: new[] { "Id", "Anio", "Calificacion", "Director", "Duracion", "Genero", "Recaudacion", "Sinopsis", "Titulo" },
                values: new object[,]
                {
                    { 1, new DateTime(1997, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9.0m, "James Cameron", 194, "Romance", 22000000000m, "Un romance épico entre dos pasajeros de diferentes clases sociales a bordo del Titanic.", "Titanic" },
                    { 2, new DateTime(1991, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.3m, "Gary Trousdale, Kirk Wise", 91, "Romance", 425463489m, "Un clásico cuento de hadas donde una joven valiente se enamora de una bestia encantada.", "La Bella y la Bestia" },
                    { 3, new DateTime(1999, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 7.1m, "Roger Michell", 124, "Romance", 363889300m, "Un librero común se enamora de una famosa actriz de cine en Londres.", "Notting Hill" },
                    { 4, new DateTime(1991, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.5m, "James Cameron", 137, "Acción", 520873854m, "Un cyborg del futuro viaja al pasado para proteger a un muchacho del destino apocalíptico.", "Terminator 2" },
                    { 5, new DateTime(1988, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.3m, "John McTiernan", 131, "Acción", 140707300m, "Un policía debe salvar a su esposa y otros rehenes de terroristas en un rascacielos.", "Die Hard" },
                    { 6, new DateTime(2015, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.1m, "George Miller", 120, "Acción", 378884760m, "En un futuro post-apocalíptico, un hombre lucha por su supervivencia en el desierto.", "Mad Max: Furia en la Carretera" },
                    { 7, new DateTime(1994, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.8m, "Robert Zemeckis", 142, "Drama", 678226205m, "La vida de un hombre con discapacidad intelectual que, sin proponérselo, influye en varios eventos definitorios del siglo XX.", "Forrest Gump" },
                    { 8, new DateTime(1993, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 9.0m, "Steven Spielberg", 195, "Drama", 321306993m, "Basada en hechos reales, sobre un empresario que salva a ciudadanos judíos durante el Holocausto.", "La Lista de Schindler" },
                    { 9, new DateTime(2002, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.5m, "Roman Polanski", 150, "Drama", 120081623m, "Un pianista judío polaco lucha por sobrevivir durante la ocupación nazi en Varsovia.", "El Pianista" },
                    { 10, new DateTime(1999, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.7m, "Lana Wachowski, Lilly Wachowski", 136, "Ciencia Ficción", 467222728m, "Un hacker descubre que la realidad es una simulación y se une a la resistencia contra máquinas conscientes.", "Matrix" },
                    { 11, new DateTime(2010, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.8m, "Christopher Nolan", 148, "Ciencia Ficción", 839289910m, "Un ladrón especializado en tecnología de sueños es contratado para implantar ideas en la mente de alguien.", "Inception" },
                    { 12, new DateTime(2014, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.6m, "Christopher Nolan", 169, "Ciencia Ficción", 731206154m, "Un piloto y un equipo de exploradores viajan a través de un agujero de gusano en busca de un nuevo hogar para la humanidad.", "Interestelar" },
                    { 13, new DateTime(2002, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.2m, "Steven Spielberg", 141, "Comedia", 352116519m, "Un estafador brillante es perseguido por un agente del FBI en una batalla de ingenio durante años.", "Atrápame Si Puedes" },
                    { 14, new DateTime(2010, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 7.2m, "Nick Park, Mark Burton", 87, "Comedia", 326487830m, "Una amistad poco probable surge entre un joven y un dinosaurio que emerge de la prehistoria.", "Mi Vecino el Dinosaurio" },
                    { 15, new DateTime(1963, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 7.5m, "Blake Edwards", 115, "Comedia", 42444000m, "Un Inspetor de policía torpe intenta resolver el robo de un famoso diamante llamado La Pantera Rosa.", "La Pantera Rosa" },
                    { 16, new DateTime(1999, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.2m, "M. Night Shyamalan", 107, "Suspenso", 672806993m, "Un niño que puede ver a los muertos busca ayuda de un psicólogo para comunicarse con los espíritus.", "El Sexto Sentido" },
                    { 17, new DateTime(1960, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.5m, "Alfred Hitchcock", 109, "Suspenso", 32000000m, "Una clásica película de suspenso sobre un motel aterrador y sus misterios oscuros.", "Psicosis" },
                    { 18, new DateTime(1995, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.6m, "David Fincher", 127, "Suspenso", 327311859m, "Dos detectives persiguen a un asesino en serie que utiliza los siete pecados capitales como motivo de sus crímenes.", "Se7en" },
                    { 19, new DateTime(2001, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.9m, "Peter Jackson", 178, "Fantasía", 871516391m, "Un hobbit debe destruir un anillo todo-poderoso en la tierra de Mordor para salvar el mundo de la oscuridad.", "El Señor de los Anillos: La Comunidad del Anillo" },
                    { 20, new DateTime(2001, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 7.6m, "Chris Columbus", 152, "Fantasía", 1027044677m, "Un joven descubre que es un mago y asiste a una escuela de magia donde enfrenta fuerzas oscuras.", "Harry Potter y la Piedra Filosofal" },
                    { 21, new DateTime(2019, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.4m, "Anthony Russo, Joe Russo", 181, "Fantasía", 2798754989m, "Los Vengadores se unen para revertir el chasquido de Thanos y salvar el universo.", "Avengers: Endgame" },
                    { 22, new DateTime(1995, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.3m, "John Lasseter", 81, "Animación", 373554033m, "Un vaquero de juguete y un astronauta deben escapar de un niño cruel y encontrar su camino a casa.", "Toy Story" },
                    { 23, new DateTime(2013, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 7.4m, "Chris Buck, Jennifer Lee", 102, "Animación", 1290990695m, "Dos hermanas mágicas deben restaurar el verano a su reino helado y reparar su relación.", "Frozen" },
                    { 24, new DateTime(2017, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 8.4m, "Lee Unkrich, Adrian Molina", 105, "Animación", 807082196m, "Un joven músico viaja al colorido y mágico Día de Muertos para descubrir los secretos de su familia.", "Coco" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Pelicula",
                keyColumn: "Id",
                keyValue: 24);
        }
    }
}
