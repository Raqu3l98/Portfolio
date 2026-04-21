package com.rsl.proyectoacbd_backend.service.impl;

import com.rsl.proyectoacbd_backend.dto.JuegoDto;
import com.rsl.proyectoacbd_backend.entities.Genero;
import com.rsl.proyectoacbd_backend.entities.Juego;
import com.rsl.proyectoacbd_backend.exception.ResourceNotFoundException;
import com.rsl.proyectoacbd_backend.mapper.JuegoMapper;
import com.rsl.proyectoacbd_backend.repository.GeneroRepository;
import com.rsl.proyectoacbd_backend.repository.JuegoRepository;
import com.rsl.proyectoacbd_backend.service.JuegoService;
import lombok.AllArgsConstructor;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
@AllArgsConstructor
public class JuegoServiceImpl implements JuegoService {

    private JuegoRepository juegoRepository;
    private GeneroRepository generoRepository;

    @Override

    public JuegoDto crearJuego(JuegoDto juegoDto) {
        Juego juegoExistente=juegoRepository.findByTituloIgnoreCase(juegoDto.getTitulo());
        if(juegoExistente!=null){
            throw new IllegalArgumentException("Ya existe otro juego son ese título.");
        }
        Juego juego = JuegoMapper.mapToJuego(juegoDto);
        Juego juegoGuardado = juegoRepository.save(juego);
        return JuegoMapper.mapToJuegoDto(juegoGuardado);
    }

    @Override
    public JuegoDto getJuegoPorID(Long juegoID) {
        Juego juego = juegoRepository.findById(juegoID).orElseThrow(() -> new ResourceNotFoundException(
                "El juego con el ID " + juegoID + " no existe en la base de datos"));

        return JuegoMapper.mapToJuegoDto(juego);
    }

    @Override
    public List<JuegoDto> getAllJuegos() {
        List<Juego> juegos = juegoRepository.findAll();
        return juegos.stream().map(JuegoMapper::mapToJuegoDto).collect(Collectors.toList());
    }

    @Override
    public JuegoDto actualizarJuego(Long juegoID, JuegoDto juegoActualizado) {
        Juego juego = juegoRepository.findById(juegoID).orElseThrow(() -> new ResourceNotFoundException(
                "El juego con el ID " + juegoID + " no existe en la base de datos"));
        Juego juegoExistente=juegoRepository.findByTituloIgnoreCase(juego.getTitulo());
        if(juegoExistente!=null && !juegoExistente.getIdJuego().equals(juegoID)){
            throw new IllegalArgumentException("Ya existe otro juego son ese título.");
        }
        juego.setTitulo(juegoActualizado.getTitulo());
        juego.setGenero(juegoActualizado.getGenero());
        juego.setDesarrolladora(juegoActualizado.getDesarrolladora());

        Juego juegoActualizadoObj = juegoRepository.save(juego);

        return JuegoMapper.mapToJuegoDto(juegoActualizadoObj);
    }

    @Override
    public void borrarJuego(Long juegoID) {
        // Verificar que existe antes de borrar
        if (!juegoRepository.existsById(juegoID)) {
            throw new ResourceNotFoundException("El juego con el ID " + juegoID + " no existe en la base de datos");
        }
        juegoRepository.deleteById(juegoID);
    }

    @Override
    public List<JuegoDto> getJuegosPorGenero(Long generoID) {
        Genero genero = generoRepository.findById(generoID).orElseThrow(() -> new ResourceNotFoundException(
                "El género con el ID " + generoID + " no existe en la base de datos"));
        List<Juego> juegos = juegoRepository.findByGenero(genero);
        return juegos.stream().map(JuegoMapper::mapToJuegoDto).collect(Collectors.toList());
    }
}
