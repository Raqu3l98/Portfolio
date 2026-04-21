package com.rsl.proyectoacbd_backend.service;



import com.rsl.proyectoacbd_backend.dto.DesarrDto;

import java.util.List;

public interface DesarrService {
    DesarrDto crearDesarrDto(DesarrDto desarrDto);

    DesarrDto getDesarrallodoraPorID(Long desarrID);

    List<DesarrDto> getAllDesarrallodoras();

    DesarrDto actualizarDesarrallodora(Long desarrID, DesarrDto desarrActualizado);

    void borrarDesarrallodora(Long desarrID);
}
