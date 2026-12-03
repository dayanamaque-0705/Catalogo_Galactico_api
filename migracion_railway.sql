-- SQL manual basado en las migraciones EF Core del proyecto.
-- dotnet-ef no pudo cargar el ensamblado debido a Windows Application Control
-- (0x800711C7); este archivo NO fue generado ni validado por EF.
--
-- PRECONDICION: usar solo en un esquema MySQL vacio, sin tablas de la API ni
-- __EFMigrationsHistory. Verificarlo antes de ejecutar:
-- SELECT table_name
-- FROM information_schema.tables
-- WHERE table_schema = DATABASE() AND table_type = 'BASE TABLE';
--
-- No ejecutar sobre una base existente o parcialmente migrada. CREATE TABLE
-- IF NOT EXISTS hace seguro repetirlo solo cuando el esquema ya coincide con
-- este estado final; no repara esquemas parciales o diferentes.
-- No contiene credenciales. No crea la base de datos.

CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `Usuarios` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Correo` varchar(254) CHARACTER SET utf8mb4 NOT NULL,
    `PasswordHash` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `CreadoEn` datetime(6) NOT NULL,
    `Rol` varchar(30) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'Usuario',
    CONSTRAINT `PK_Usuarios` PRIMARY KEY (`Id`),
    CONSTRAINT `IX_Usuarios_Correo` UNIQUE (`Correo`)
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `Personajes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nombre` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Especie` varchar(80) CHARACTER SET utf8mb4 NOT NULL,
    `Faccion` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Afiliacion` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Estado` longtext CHARACTER SET utf8mb4 NOT NULL,
    `FuerzaSensitivo` tinyint(1) NOT NULL,
    `Rango` varchar(50) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'Recluta',
    `XP` int NOT NULL DEFAULT 0,
    `IdentidadSecretaCifrada` varchar(1200) CHARACTER SET utf8mb4 NULL,
    `UsuarioId` int NULL,
    CONSTRAINT `PK_Personajes` PRIMARY KEY (`Id`),
    INDEX `IX_Personajes_UsuarioId` (`UsuarioId`),
    CONSTRAINT `FK_Personajes_Usuarios_UsuarioId`
        FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios` (`Id`) ON DELETE SET NULL
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `Cartas` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `PersonajeId` int NOT NULL,
    `Poder` int NOT NULL,
    `HabilidadEspecial` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Arma` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `NivelPeligrosidad` int NOT NULL,
    `ImagenUrl` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Cartas` PRIMARY KEY (`Id`),
    INDEX `IX_Cartas_PersonajeId` (`PersonajeId`),
    CONSTRAINT `FK_Cartas_Personajes_PersonajeId`
        FOREIGN KEY (`PersonajeId`) REFERENCES `Personajes` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE IF NOT EXISTS `Eventos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nombre` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
    `Fecha` int NOT NULL,
    `Ubicacion` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Descripcion` longtext CHARACTER SET utf8mb4 NOT NULL,
    `Participantes` longtext CHARACTER SET utf8mb4 NOT NULL,
    `ResultadoGanador` varchar(80) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_Eventos` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

INSERT IGNORE INTO `Personajes`
    (`Id`, `Nombre`, `Especie`, `Faccion`, `Afiliacion`, `Estado`,
     `FuerzaSensitivo`, `Rango`, `XP`, `IdentidadSecretaCifrada`, `UsuarioId`)
VALUES
    (1, 'Luke Skywalker', 'Humano', 'Rebelde', 'Alianza Rebelde', 'Vivo', 1, 'Recluta', 0, NULL, NULL),
    (2, 'Darth Vader', 'Humano/Cyborg', 'Imperio', 'Sith', 'Vivo', 1, 'Recluta', 0, NULL, NULL),
    (3, 'Han Solo', 'Humano', 'Rebelde', 'Contrabandista', 'Vivo', 0, 'Recluta', 0, NULL, NULL);

INSERT IGNORE INTO `Cartas`
    (`Id`, `PersonajeId`, `Poder`, `HabilidadEspecial`, `Arma`, `NivelPeligrosidad`, `ImagenUrl`)
VALUES
    (1, 1, 85, 'Reflejos Jedi', 'Sable de luz verde', 8, 'url_luke.jpg'),
    (2, 2, 95, 'Estrangulamiento con la Fuerza', 'Sable de luz rojo', 10, 'url_vader.jpg'),
    (3, 3, 60, 'Disparo rápido', 'Blaster pesado', 6, 'url_han.jpg');

INSERT IGNORE INTO `Eventos`
    (`Id`, `Nombre`, `Fecha`, `Ubicacion`, `Descripcion`, `Participantes`, `ResultadoGanador`)
VALUES
    (1, 'Batalla de Yavin', 0, 'Yavin 4', 'Destrucción de la primera Estrella de la Muerte', '1,2,3', 'Rebeldes'),
    (2, 'Misión en Lothal', -5, 'Lothal', 'Incursión temprana del Imperio', '2', 'Imperio'),
    (3, 'Batalla de Endor', 4, 'Luna de Endor', 'Caída del Imperio', '1,2,3', 'Rebeldes');

INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES
    ('20261109055209_Inicial', '9.0.0'),
    ('20261109060455_InicialConCatalogos', '9.0.0'),
    ('20261109060910_InicialConCatalogosyEventos', '9.0.0'),
    ('20261109222913_SistemaXPAndRango', '9.0.0'),
    ('20261110033949_PersistenciaYProteccionDatos', '9.0.0'),
    ('20261203050000_PropiedadPersonajeYRoles', '9.0.0');
