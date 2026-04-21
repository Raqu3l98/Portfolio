package com.rsl.proyectoacbd_backend.dto;

import com.rsl.proyectoacbd_backend.entities.Desarrolladora;
import com.rsl.proyectoacbd_backend.entities.Genero;
import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

@Setter
@Getter
@NoArgsConstructor
@AllArgsConstructor
public class JuegoDto {
    private Long id_juego;
    private String titulo;
    private Genero genero;
    private Desarrolladora desarrolladora;


}
