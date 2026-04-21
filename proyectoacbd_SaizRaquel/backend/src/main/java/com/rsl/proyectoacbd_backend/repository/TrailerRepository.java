package com.rsl.proyectoacbd_backend.repository;

import com.rsl.proyectoacbd_backend.entities.Trailer;
import org.springframework.data.jpa.repository.JpaRepository;

public interface TrailerRepository extends JpaRepository<Trailer, Long> {
    Trailer findByJuego_IdJuegoAndDuracionTrailerAndIndieAndPresentadoAndPreshow(
            Long juegoId, Double duracionTrailer, Boolean indie, Boolean presentado, Boolean preshow
    );
}
