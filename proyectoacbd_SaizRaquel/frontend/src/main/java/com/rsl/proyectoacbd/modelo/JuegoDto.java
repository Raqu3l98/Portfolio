package com.rsl.proyectoacbd.modelo;

import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

/**
 * DTO para transferir datos de Juego entre frontend y backend.
 * 
 * @author RAQUEL
 */
@Setter
@Getter
@AllArgsConstructor
@NoArgsConstructor
public class JuegoDto {
    private Long id_juego;
    private String titulo;
    private GeneroDto genero;
    private DesarrolladoraDto desarrolladora;

    @Override
    public String toString() {
        return titulo;
    }

}
