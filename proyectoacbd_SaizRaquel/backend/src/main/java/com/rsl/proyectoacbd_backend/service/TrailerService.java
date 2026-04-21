package com.rsl.proyectoacbd_backend.service;

import com.rsl.proyectoacbd_backend.dto.TrailerDto;

import java.util.List;

public interface TrailerService {
    TrailerDto crearTrailer(TrailerDto trailerDto);

    TrailerDto getTrailerPorID(Long trailerID);

    List<TrailerDto> getAllTrailers();

    TrailerDto actualizarTrailer(Long trailerID, TrailerDto trailerActualizado);

    void borrarTrailer(Long trailerID);
}
