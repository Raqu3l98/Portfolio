package com.rsl.proyectoacbd_backend.mapper;


import com.rsl.proyectoacbd_backend.dto.GeneroDto;
import com.rsl.proyectoacbd_backend.entities.Genero;

public class GeneroMapper {
    public static GeneroDto mapToGeneroDto(Genero genero){
        return  new GeneroDto(
               genero.getId_genero(),
                genero.getNombreGenero()
        );
    }
    public static Genero mapToGenero(GeneroDto generoDto){
        return new Genero(generoDto.getId_genero(),generoDto.getNombreGenero());
    }
}
