package com.rsl.proyectoacbd_backend.service;



import com.rsl.proyectoacbd_backend.dto.GeneroDto;

import java.util.List;

public interface GeneroService {
    GeneroDto crearGenero(GeneroDto generoDto);

    GeneroDto getGeneroPorID(Long generoID);

    List<GeneroDto> getAllGeneros();

    GeneroDto actualizarGenero(Long generoID, GeneroDto generoActualizado);

    void borrarGenero(Long generoID);
}
