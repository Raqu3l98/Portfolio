package com.rsl.proyectoacbd.modelo;

import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

/**
 * DTO para transferir datos de Desarrolladora entre frontend y backend.
 * 
 * @author RAQUEL
 */
@Setter
@Getter
@AllArgsConstructor
@NoArgsConstructor
public class DesarrolladoraDto {

    private Long id_desarrolladora;
    private String nombreDesarr;
    private String paisDesarr;

    @Override
    public String toString() {
        return nombreDesarr;
    }

}
