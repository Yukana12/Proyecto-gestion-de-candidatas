
---tablas asociadas a candidata ----

---- tabla album ---

CREATE TABLE album (
	id_album INT IDENTITY NOT NULL,
	nombre_album VARCHAR (100), 
	fecha_de_creacion DATETIME NOT NULL DEFAULT GETDATE(), 
	id_candidata INT NOT NULL, 

	CONSTRAINT pk_album PRIMARY KEY (id_album), 
	CONSTRAINT fk_album_candidata FOREIGN KEY (id_candidata) REFERENCES candidata(id_candidata)
); 

---tabla foto -----

CREATE TABLE foto (
	id_foto INT IDENTITY NOT NULL, 
	ruta_archivo VARCHAR (MAX) NOT NULL, 
	descripcion VARCHAR (MAX), 
	fecha_de_Subida DATETIME NOT NULL DEFAULT GETDATE(), 
	id_album INT NOT NULL, 

	CONSTRAINT pk_foto PRIMARY KEY (id_foto), 
	CONSTRAINT fk_foto_album FOREIGN KEY (id_album) REFERENCES album (id_album)
); 

------ tabla comentario -------

CREATE TABLE comentario (
	id_comentario int identity NOT NULL, 
	contenido VARCHAR (MAX),
	fecha_de_Comentario DATETIME NOT NULL DEFAULT GETDATE(), 
	id_foto INT NOT NULL, 
	cedula_estudiante VARCHAR (10) NOT NULL,

	CONSTRAINT pk_comentario PRIMARY KEY (id_comentario), 
	CONSTRAINT fk_comentario_foto FOREIGN KEY (id_foto) REFERENCES foto (id_foto), 
	CONSTRAINT fk_comentario_estudiante FOREIGN KEY (cedula_estudiante) REFERENCES estudiante (cedula_persona)

); 
select * from album; 
select * from foto; 
select * from comentario; 




--DROP TABLE foto;
--DROP TABLE album;
--DROP TABLE comentario; 


