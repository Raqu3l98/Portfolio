package com.rsl.proyectoacbd.modelo;

import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

/**
 * DTO para transferir datos de Trailer entre frontend y backend.
 *
 * @author RAQUEL
 */
@Setter
@Getter
@AllArgsConstructor
@NoArgsConstructor
public class TrailerDto {

    private Long id_trailer;
    private Long juegoId;
    private String tituloJuego;
    private Double duracionTrailer;
    private Boolean indie;
    private Boolean presentado;
    private Boolean preshow;
    private Double precioTrailer;

    @Override
    public String toString() {
        String titulo = (tituloJuego != null) ? tituloJuego : "Sin título";
        String precio = (precioTrailer != null) ? String.format("%.2f", precioTrailer) : "0.00";
        return titulo + " - " + precio + "$";
    }

}
