package com.rsl.proyectoacbd_backend.repository;


import com.rsl.proyectoacbd_backend.entities.Genero;
import org.springframework.data.jpa.repository.JpaRepository;


public interface GeneroRepository extends JpaRepository<Genero, Long> {
    Genero findByNombreGeneroIgnoreCase(String nombreGenero);

    boolean existsByNombreGeneroIgnoreCase(String nombreGenero);
}
