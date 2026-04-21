package com.rsl.proyectoacbd_backend.dto;
import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

@Setter
@Getter
@NoArgsConstructor
@AllArgsConstructor
public class DesarrDto {
    private Long id_desarrolladora;
    private String nombreDesarr;
    private String paisDesarr;
}
