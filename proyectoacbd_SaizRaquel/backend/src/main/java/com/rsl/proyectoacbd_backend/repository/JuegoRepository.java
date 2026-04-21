package com.rsl.proyectoacbd_backend.repository;

import com.rsl.proyectoacbd_backend.entities.Genero;
import com.rsl.proyectoacbd_backend.entities.Juego;
import java.util.List;
import org.springframework.data.jpa.repository.JpaRepository;

public interface JuegoRepository extends JpaRepository<Juego,Long> {
    List<Juego> findByGenero(Genero genero);
    Juego findByTituloIgnoreCase(String titulo);
    boolean existsByTituloIgnoreCase(String titulo);
}
