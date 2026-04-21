package com.rsl.proyectoacbd_backend.mapper;


import com.rsl.proyectoacbd_backend.dto.TrailerDto;
import com.rsl.proyectoacbd_backend.entities.Trailer;

public class TrailerMapper {
    public static TrailerDto mapToTrailerDto(Trailer trailer) {
        return new TrailerDto(
                trailer.getId_trailer(),
                trailer.getJuego().getIdJuego(),
                trailer.getJuego().getTitulo(),
                trailer.getDuracionTrailer(),
                trailer.getIndie(),
                trailer.getPresentado(),
                trailer.getPreshow(),
                trailer.getPrecioTrailer()
        );
    }

    public static Trailer mapToTrailer(TrailerDto trailerDto) {
        Trailer trailer = new Trailer();
        trailer.setId_trailer(trailerDto.getId_trailer());
        trailer.setDuracionTrailer(trailerDto.getDuracionTrailer());
        trailer.setIndie(trailerDto.getIndie());
        trailer.setPresentado(trailerDto.getPresentado());
        trailer.setPreshow(trailerDto.getPreshow());
        trailer.setPrecioTrailer(trailerDto.getPrecioTrailer());
        return trailer;
    }
}
