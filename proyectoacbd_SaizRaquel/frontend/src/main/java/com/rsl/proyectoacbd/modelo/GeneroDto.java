package com.rsl.proyectoacbd.modelo;

import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

/**
 * DTO para transferir datos de Género entre frontend y backend.
 * 
 * @author RAQUEL
 */
@Setter
@Getter
@AllArgsConstructor
@NoArgsConstructor
public class GeneroDto {
    private Long id_genero;
    private String nombreGenero;

    @Override
    public String toString() {
        return nombreGenero;
    }

}
