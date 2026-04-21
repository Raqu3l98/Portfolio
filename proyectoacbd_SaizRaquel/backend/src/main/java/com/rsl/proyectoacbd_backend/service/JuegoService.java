package com.rsl.proyectoacbd_backend.service;

import com.rsl.proyectoacbd_backend.dto.JuegoDto;

import java.util.List;

public interface JuegoService {
    JuegoDto crearJuego(JuegoDto juegoDto);

    JuegoDto getJuegoPorID(Long juegoID);

    List<JuegoDto> getAllJuegos();

    JuegoDto actualizarJuego(Long juegoID, JuegoDto juegoActualizado);

    void borrarJuego(Long juegoID);
    List<JuegoDto> getJuegosPorGenero(Long generoID);
}
