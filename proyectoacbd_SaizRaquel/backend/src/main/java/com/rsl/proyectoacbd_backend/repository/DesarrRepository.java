package com.rsl.proyectoacbd_backend.repository;

import com.rsl.proyectoacbd_backend.entities.Desarrolladora;
import org.springframework.data.jpa.repository.JpaRepository;



public interface DesarrRepository extends JpaRepository<Desarrolladora,Long> {
    Desarrolladora findByNombreDesarrIgnoreCase(String nombreDesarr);
    boolean existsByNombreDesarrIgnoreCase(String nombreDesarr);
}
