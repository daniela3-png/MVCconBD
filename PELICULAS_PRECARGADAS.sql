-- Script SQL: Películas Precargadas en MovieFlix
-- Este script contiene el INSERT de las 24 películas insertadas en la migración

SET IDENTITY_INSERT [Pelicula] ON;

INSERT INTO [Pelicula] ([Id], [Anio], [Calificacion], [Director], [Duracion], [Genero], [Recaudacion], [Sinopsis], [Titulo])
VALUES
-- ROMANCE
(1, '1997-01-01', 9.0, 'James Cameron', 194, 'Romance', 22000000000, 'Un romance épico entre dos pasajeros de diferentes clases sociales a bordo del Titanic.', 'Titanic'),
(2, '1991-11-22', 8.3, 'Gary Trousdale, Kirk Wise', 91, 'Romance', 425463489, 'Un clásico cuento de hadas donde una joven valiente se enamora de una bestia encantada.', 'La Bella y la Bestia'),
(3, '1999-05-28', 7.1, 'Roger Michell', 124, 'Romance', 363889300, 'Un librero común se enamora de una famosa actriz de cine en Londres.', 'Notting Hill'),

-- ACCIÓN
(4, '1991-07-01', 8.5, 'James Cameron', 137, 'Acción', 520873854, 'Un cyborg del futuro viaja al pasado para proteger a un muchacho del destino apocalíptico.', 'Terminator 2'),
(5, '1988-07-15', 8.3, 'John McTiernan', 131, 'Acción', 140707300, 'Un policía debe salvar a su esposa y otros rehenes de terroristas en un rascacielos.', 'Die Hard'),
(6, '2015-05-15', 8.1, 'George Miller', 120, 'Acción', 378884760, 'En un futuro post-apocalíptico, un hombre lucha por su supervivencia en el desierto.', 'Mad Max: Furia en la Carretera'),

-- DRAMA
(7, '1994-07-06', 8.8, 'Robert Zemeckis', 142, 'Drama', 678226205, 'La vida de un hombre con discapacidad intelectual que, sin proponérselo, influye en varios eventos definitorios del siglo XX.', 'Forrest Gump'),
(8, '1993-12-15', 9.0, 'Steven Spielberg', 195, 'Drama', 321306993, 'Basada en hechos reales, sobre un empresario que salva a ciudadanos judíos durante el Holocausto.', 'La Lista de Schindler'),
(9, '2002-09-27', 8.5, 'Roman Polanski', 150, 'Drama', 120081623, 'Un pianista judío polaco lucha por sobrevivir durante la ocupación nazi en Varsovia.', 'El Pianista'),

-- CIENCIA FICCIÓN
(10, '1999-03-31', 8.7, 'Lana Wachowski, Lilly Wachowski', 136, 'Ciencia Ficción', 467222728, 'Un hacker descubre que la realidad es una simulación y se une a la resistencia contra máquinas conscientes.', 'Matrix'),
(11, '2010-07-16', 8.8, 'Christopher Nolan', 148, 'Ciencia Ficción', 839289910, 'Un ladrón especializado en tecnología de sueños es contratado para implantar ideas en la mente de alguien.', 'Inception'),
(12, '2014-11-05', 8.6, 'Christopher Nolan', 169, 'Ciencia Ficción', 731206154, 'Un piloto y un equipo de exploradores viajan a través de un agujero de gusano en busca de un nuevo hogar para la humanidad.', 'Interestelar'),

-- COMEDIA
(13, '2002-12-25', 8.2, 'Steven Spielberg', 141, 'Comedia', 352116519, 'Un estafador brillante es perseguido por un agente del FBI en una batalla de ingenio durante años.', 'Atrápame Si Puedes'),
(14, '2010, 6, 25', 6.0, 'Dennis Dugan', 102, 'Comedia', 271430189, 'Cinco amigos de la infancia se reúnen después de treinta años para rendir homenaje a su antiguo entrenador de baloncesto, pasando un fin de semana salvaje junto a sus familias.', 'Son Como Niños'),
(15, '1963-12-18', 7.5, 'Blake Edwards', 115, 'Comedia', 42444000, 'Un Inspetor de policía torpe intenta resolver el robo de un famoso diamante llamado La Pantera Rosa.', 'La Pantera Rosa'),

-- SUSPENSO
(16, '1999-08-06', 8.2, 'M. Night Shyamalan', 107, 'Suspenso', 672806993, 'Un niño que puede ver a los muertos busca ayuda de un psicólogo para comunicarse con los espíritus.', 'El Sexto Sentido'),
(17, '1960-12-08', 8.5, 'Alfred Hitchcock', 109, 'Suspenso', 32000000, 'Una clásica película de suspenso sobre un motel aterrador y sus misterios oscuros.', 'Psicosis'),
(18, '1995-09-22', 8.6, 'David Fincher', 127, 'Suspenso', 327311859, 'Dos detectives persiguen a un asesino en serie que utiliza los siete pecados capitales como motivo de sus crímenes.', 'Se7en'),

-- FANTASÍA
(19, '2001-12-19', 8.9, 'Peter Jackson', 178, 'Fantasía', 871516391, 'Un hobbit debe destruir un anillo todo-poderoso en la tierra de Mordor para salvar el mundo de la oscuridad.', 'El Señor de los Anillos: La Comunidad del Anillo'),
(20, '2001-11-16', 7.6, 'Chris Columbus', 152, 'Fantasía', 1027044677, 'Un joven descubre que es un mago y asiste a una escuela de magia donde enfrenta fuerzas oscuras.', 'Harry Potter y la Piedra Filosofal'),
(21, '2019-04-26', 8.4, 'Anthony Russo, Joe Russo', 181, 'Fantasía', 2798754989, 'Los Vengadores se unen para revertir el chasquido de Thanos y salvar el universo.', 'Avengers: Endgame'),

-- ANIMACIÓN
(22, '1995-11-22', 8.3, 'John Lasseter', 81, 'Animación', 373554033, 'Un vaquero de juguete y un astronauta deben escapar de un niño cruel y encontrar su camino a casa.', 'Toy Story'),
(23, '2013-11-27', 7.4, 'Chris Buck, Jennifer Lee', 102, 'Animación', 1290990695, 'Dos hermanas mágicas deben restaurar el verano a su reino helado y reparar su relación.', 'Frozen'),
(24, '2017-11-22', 8.4, 'Lee Unkrich, Adrian Molina', 105, 'Animación', 807082196, 'Un joven músico viaja al colorido y mágico Día de Muertos para descubrir los secretos de su familia.', 'Coco');

SET IDENTITY_INSERT [Pelicula] OFF;

-- Verificar que las películas fueron insertadas
SELECT COUNT(*) AS 'Total de Películas' FROM [Pelicula];

-- Ver películas por género
SELECT [Genero], COUNT(*) AS 'Cantidad' FROM [Pelicula] GROUP BY [Genero] ORDER BY [Genero];

-- Ver todas las películas ordenadas por género y año
SELECT [Id], [Titulo], [Genero], [Anio], [Calificacion], [Director]
FROM [Pelicula]
ORDER BY [Genero], [Anio] DESC;
