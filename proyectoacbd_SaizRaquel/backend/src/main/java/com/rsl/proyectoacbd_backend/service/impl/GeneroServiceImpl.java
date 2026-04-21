package com.rsl.proyectoacbd_backend.service.impl;

import com.rsl.proyectoacbd_backend.dto.GeneroDto;
import com.rsl.proyectoacbd_backend.entities.Genero;
import com.rsl.proyectoacbd_backend.exception.ResourceNotFoundException;
import com.rsl.proyectoacbd_backend.mapper.GeneroMapper;
import com.rsl.proyectoacbd_backend.repository.GeneroRepository;
import com.rsl.proyectoacbd_backend.service.GeneroService;
import lombok.AllArgsConstructor;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
@AllArgsConstructor
public class GeneroServiceImpl implements GeneroService {
    private GeneroRepository generoRepository;
    @Override
    public GeneroDto crearGenero(GeneroDto generoDto) {
        Genero generoExistente=generoRepository.findByNombreGeneroIgnoreCase(generoDto.getNombreGenero());
        if(generoExistente!=null){
            throw new IllegalArgumentException("Ya existe otro género son ese nombre.");
        }
        Genero genero = GeneroMapper.mapToGenero(generoDto);
        Genero generoGuardado = generoRepository.save(genero);
        return GeneroMapper.mapToGeneroDto(generoGuardado);
    }

    @Override
    public GeneroDto getGeneroPorID(Long generoID) {
        Genero genero = generoRepository.findById(generoID).orElseThrow(() ->
                new ResourceNotFoundException("El género con el ID " + generoID + " no existe en la base de datos"));

        return GeneroMapper.mapToGeneroDto(genero);
    }

    @Override
    public List<GeneroDto> getAllGeneros() {
        List<Genero> generos = generoRepository.findAll();
        return generos.stream().map((genero) -> GeneroMapper.mapToGeneroDto(genero)).collect(Collectors.toList());
    }

    @Override
    public GeneroDto actualizarGenero(Long generoID, GeneroDto generoActualizado) {
        Genero genero = generoRepository.findById(generoID).orElseThrow(() ->
                new ResourceNotFoundException("El género con el ID " + generoID + " no existe en la base de datos"));
        Genero generoExistente=generoRepository.findByNombreGeneroIgnoreCase(generoActualizado.getNombreGenero());
        if(generoExistente!=null&& !generoExistente.getId_genero().equals(generoID)){
            throw new IllegalArgumentException("Ya existe otro género son ese nombre.");
        }
        genero.setNombreGenero(generoActualizado.getNombreGenero());

        Genero generoActualizadoObj = generoRepository.save(genero);

        return GeneroMapper.mapToGeneroDto(generoActualizadoObj);
    }

    @Override
    public void borrarGenero(Long generoID) {
        Genero genero = generoRepository.findById(generoID).orElseThrow(() ->
                new ResourceNotFoundException("El género con el ID " + generoID + " no existe en la base de datos"));

        generoRepository.deleteById(generoID);
    }
}
