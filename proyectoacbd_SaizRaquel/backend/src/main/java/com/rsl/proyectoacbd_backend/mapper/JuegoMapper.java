package com.rsl.proyectoacbd_backend.mapper;

import com.rsl.proyectoacbd_backend.dto.JuegoDto;
import com.rsl.proyectoacbd_backend.entities.Juego;

public class JuegoMapper {
    public static JuegoDto mapToJuegoDto(Juego juego){
    return  new JuegoDto(
            juego.getIdJuego(),
            juego.getTitulo(),
            juego.getGenero(),
            juego.getDesarrolladora()
    );
    }
    public static Juego mapToJuego(JuegoDto juegoDto){
        return new Juego(juegoDto.getId_juego(),juegoDto.getTitulo(),juegoDto.getGenero(),juegoDto.getDesarrolladora());
    }
}
