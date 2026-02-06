CREATE TABLE resultado_eleccion (
    id_resultado INT IDENTITY PRIMARY KEY,
    dignidad INT NOT NULL,          -- 1 Reina, 2 Fotogenia
    id_candidata INT NOT NULL,
    votos INT NOT NULL,
    porcentaje DECIMAL(5,2) NOT NULL,
    fecha_generacion DATETIME DEFAULT GETDATE(),

    CONSTRAINT fk_resultado_candidata 
        FOREIGN KEY (id_candidata) REFERENCES candidata(id_candidata)
);

CREATE TABLE voto(
    id_candidata INT NOT NULL,
	fecha_voto DATETIME NOT NULL DEFAULT GETDATE(), 
 	cedula_estudiante VARCHAR (10) NOT NULL, 
	dignidad INT NOT NULL, 

	CONSTRAINT pk_voto PRIMARY KEY (cedula_estudiante, dignidad),
	CONSTRAINT fk_voto_estudiante_r FOREIGN KEY (cedula_estudiante) REFERENCES estudiante (cedula_persona), 
	CONSTRAINT fk_voto_candidata_r FOREIGN KEY (id_candidata) REFERENCES candidata (id_candidata)
); 


--crear vistas para resultado -----
----------------------------------------------
SELECT 
    id_candidata,
    COUNT(*) AS total_votos
FROM voto
GROUP BY id_candidata
ORDER BY total_votos DESC;

select * from candidata; 

select *  from voto; 


--DROP TABLE voto_fotogenia;
--DROP TABLE voto_reina; 
