package com.rsl.proyectoacbd_backend.mapper;


import com.rsl.proyectoacbd_backend.dto.DesarrDto;
import com.rsl.proyectoacbd_backend.entities.Desarrolladora;

public class DesarrMapper {
    public static DesarrDto mapToDesarrolladoraDto(Desarrolladora desarrolladora) {
        return new DesarrDto(
                desarrolladora.getId_desarrolladora(),
                desarrolladora.getNombreDesarr(),
                desarrolladora.getPaisDesarr()
        );
    }

    public static Desarrolladora mapToDesarrolladora(DesarrDto desarrDto) {
        return new Desarrolladora(desarrDto.getId_desarrolladora(),desarrDto.getNombreDesarr(),desarrDto.getPaisDesarr());
    }
}
