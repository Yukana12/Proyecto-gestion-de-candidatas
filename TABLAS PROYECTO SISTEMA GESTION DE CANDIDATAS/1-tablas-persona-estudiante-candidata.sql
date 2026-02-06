
-- tablas de los actores del sistem o entidades principales 

--- CREAR TABLA PERSONA ----

CREATE TABLE persona (
	cedula_persona VARCHAR (10) NOT NULL, 
	nombres VARCHAR (100), 
	apellidos  VARCHAR (100), 
	usuario  VARCHAR (100) NOT NULL, 
	contrasena  VARCHAR (100) NOT NULL, 
	rol_persona INT,

	CONSTRAINT pk_persona PRIMARY KEY (cedula_persona)
);

---- CREAR TABLA ESTUDIANTE ----

CREATE TABLE estudiante(
	cedula_persona VARCHAR (10) NOT  NULL,
	matricula VARCHAR (100),

	CONSTRAINT pk_estudiante PRIMARY KEY (cedula_persona),
	CONSTRAINT fk_estudiante_persona FOREIGN KEY (cedula_persona) REFERENCES persona(cedula_persona) 
); 
INSERT INTO estudiante (cedula_persona, matricula)
SELECT p.cedula_persona, 'N/A'
FROM persona p
WHERE p.rol_persona = 1
  AND NOT EXISTS (
      SELECT 1 FROM estudiante e 
      WHERE e.cedula_persona = p.cedula_persona
  );
CREATE TRIGGER TR_persona_Insert_estudiante
ON persona
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO estudiante (cedula_persona)
    SELECT i.cedula_persona
    FROM inserted i
    WHERE i.rol_persona = 1   -- (tu rol estudiante)
      AND NOT EXISTS (
          SELECT 1
          FROM estudiante e
          WHERE e.cedula_persona = i.cedula_persona
      );
END;

ALTER TABLE estudiante
ADD CONSTRAINT DF_estudiante_matricula DEFAULT ('N/A') FOR matricula;

--- CREAR TABLA CANDIDATA ----

CREATE TABLE candidata (
	id_candidata int identity, 
	nombres VARCHAR (100), 
	apellidos  VARCHAR (100), 
	promedio DECIMAL (4,2), 
	carrera VARCHAR (50), 
	semestre_actual VARCHAR (50), 
	pasatiempos VARCHAR (500), 
	aspiraciones VARCHAR (500), 
	habilidades VARCHAR (500), 

	CONSTRAINT pk_candidata PRIMARY KEY (id_candidata)
); 

ALTER TABLE candidata ADD dignidad INT NOT NULL DEFAULT 0;

ALTER TABLE candidata
ADD CONSTRAINT CK_candidata_dignidad
CHECK (dignidad IN (0,1,2));

select * from persona ; 

select * from estudiante;
select * from candidata; 
--DROP TABLE persona; 
--DROP TABLE estudiante; 
--DROP table candidata; 

--DELETE e
--FROM estudiante e
--JOIN persona p ON p.cedula_persona = e.cedula_persona
--WHERE p.rol_persona <> 1;

