package com.rsl.proyectoacbd_backend.dto;
import com.rsl.proyectoacbd_backend.entities.Juego;
import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

@Setter
@Getter
@NoArgsConstructor
@AllArgsConstructor
public class TrailerDto {
    private Long id_trailer;
    private Long juegoId;
    private String tituloJuego;
    private Double duracionTrailer;
    private Boolean indie;
    private Boolean presentado;
    private Boolean preshow;
    private Double precioTrailer;
}
