package com.rsl.proyectoacbd_backend.dto;
import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;

@Setter
@Getter
@NoArgsConstructor
@AllArgsConstructor
public class GeneroDto {
    private Long id_genero;
    private String nombreGenero;

    @Override
    public String toString() {
        return nombreGenero;
    }
    
}
