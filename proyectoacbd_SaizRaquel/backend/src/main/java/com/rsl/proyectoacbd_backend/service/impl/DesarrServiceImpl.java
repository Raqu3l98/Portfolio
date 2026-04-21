package com.rsl.proyectoacbd_backend.service.impl;

import com.rsl.proyectoacbd_backend.dto.DesarrDto;
import com.rsl.proyectoacbd_backend.entities.Desarrolladora;
import com.rsl.proyectoacbd_backend.entities.Juego;
import com.rsl.proyectoacbd_backend.exception.ResourceNotFoundException;
import com.rsl.proyectoacbd_backend.mapper.DesarrMapper;
import com.rsl.proyectoacbd_backend.mapper.JuegoMapper;
import com.rsl.proyectoacbd_backend.repository.DesarrRepository;
import com.rsl.proyectoacbd_backend.service.DesarrService;
import lombok.AllArgsConstructor;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
@AllArgsConstructor
public class DesarrServiceImpl implements DesarrService {
    private DesarrRepository desarrRepository;

    @Override
    public DesarrDto crearDesarrDto(DesarrDto desarrDto) {
        Desarrolladora desarrollarodaExistente=desarrRepository.findByNombreDesarrIgnoreCase(desarrDto.getNombreDesarr());
        if(desarrollarodaExistente!=null){
            throw new IllegalArgumentException("Ya existe otra desarrolladora son ese nombre.");
        }
        Desarrolladora desarrolladora = DesarrMapper.mapToDesarrolladora(desarrDto);
        Desarrolladora desarrolladoraGuardada = desarrRepository.save(desarrolladora);
        return DesarrMapper.mapToDesarrolladoraDto(desarrolladoraGuardada);
    }

    @Override
    public DesarrDto getDesarrallodoraPorID(Long desarrID) {
        Desarrolladora desarrolladora = desarrRepository.findById(desarrID).orElseThrow(() ->
                new ResourceNotFoundException("La desarrolladora con el ID " + desarrID + " no existe en la base de datos"));

        return DesarrMapper.mapToDesarrolladoraDto(desarrolladora);
    }

    @Override
    public List<DesarrDto> getAllDesarrallodoras() {
        List<Desarrolladora> desarrolladoras = desarrRepository.findAll();
        return desarrolladoras.stream().map((desarrolladora) ->
                DesarrMapper.mapToDesarrolladoraDto(desarrolladora))
                .collect(Collectors.toList());
    }

    @Override
    public DesarrDto actualizarDesarrallodora(Long desarrID, DesarrDto desarrActualizado) {
        Desarrolladora desarrolladora = desarrRepository.findById(desarrID).orElseThrow(() ->
                new ResourceNotFoundException("La desarrolladora con el ID " + desarrID + " no existe en la base de datos"));
        desarrolladora.setNombreDesarr(desarrActualizado.getNombreDesarr());
        desarrolladora.setPaisDesarr(desarrActualizado.getPaisDesarr());
        Desarrolladora desarrolladorExistente=desarrRepository.findByNombreDesarrIgnoreCase(desarrolladora.getNombreDesarr());
        if(desarrolladorExistente!=null && !desarrolladorExistente.getId_desarrolladora().equals(desarrID)){
            throw new IllegalArgumentException("Ya existe otra desarrolladora son ese nombre.");
        }
        Desarrolladora desarrActualizadaObj = desarrRepository.save(desarrolladora);

        return DesarrMapper.mapToDesarrolladoraDto(desarrActualizadaObj);
    }

    @Override
    public void borrarDesarrallodora(Long desarrID) {
        Desarrolladora desarrolladora = desarrRepository.findById(desarrID).orElseThrow(() ->
                new ResourceNotFoundException("La desarrolladora con el ID " + desarrID + " no existe en la base de datos"));

        desarrRepository.deleteById(desarrID);

    }
}
