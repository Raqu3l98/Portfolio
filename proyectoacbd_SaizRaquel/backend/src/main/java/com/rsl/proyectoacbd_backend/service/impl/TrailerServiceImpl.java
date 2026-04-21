package com.rsl.proyectoacbd_backend.service.impl;

import com.rsl.proyectoacbd_backend.dto.TrailerDto;
import com.rsl.proyectoacbd_backend.entities.Juego;
import com.rsl.proyectoacbd_backend.entities.Trailer;
import com.rsl.proyectoacbd_backend.exception.ResourceNotFoundException;
import com.rsl.proyectoacbd_backend.mapper.TrailerMapper;
import com.rsl.proyectoacbd_backend.repository.JuegoRepository;
import com.rsl.proyectoacbd_backend.repository.TrailerRepository;
import com.rsl.proyectoacbd_backend.service.TrailerService;
import lombok.AllArgsConstructor;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
@AllArgsConstructor
public class TrailerServiceImpl implements TrailerService {

    private TrailerRepository trailerRepository;
    private JuegoRepository juegoRepository;

    @Override
    public TrailerDto crearTrailer(TrailerDto trailerDto) {
        if (trailerDto.getJuegoId() == null) {
            throw new IllegalArgumentException("Debes seleccionar un juego para el tráiler");
        }
        Juego juego = juegoRepository.findById(trailerDto.getJuegoId()).orElseThrow(() -> new IllegalArgumentException("El juego no existe en la base de datos"));
        Trailer trailerExistente = trailerRepository.findByJuego_IdJuegoAndDuracionTrailerAndIndieAndPresentadoAndPreshow(
                trailerDto.getJuegoId(), trailerDto.getDuracionTrailer(), trailerDto.getIndie(), trailerDto.getPresentado(), trailerDto.getPreshow());
        if (trailerExistente != null) {
            throw new IllegalArgumentException("Ya existe un tráiler con esos datos");
        }
        Trailer trailer = TrailerMapper.mapToTrailer(trailerDto);
        trailer.setJuego(juego);
        Trailer trailerGuardado = trailerRepository.save(trailer);
        return TrailerMapper.mapToTrailerDto(trailerGuardado);
    }

    @Override
    public TrailerDto getTrailerPorID(Long trailerID) {
        Trailer trailer = trailerRepository.findById(trailerID).orElseThrow(() -> new ResourceNotFoundException(
                "El trailer con el ID " + trailerID + " no existe en la base de datos"));
        return TrailerMapper.mapToTrailerDto(trailer);
    }

    @Override
    public List<TrailerDto> getAllTrailers() {
        List<Trailer> trailers = trailerRepository.findAll();
        return trailers.stream().map(TrailerMapper::mapToTrailerDto).collect(Collectors.toList());
    }

    @Override
    public TrailerDto actualizarTrailer(Long trailerID, TrailerDto trailerActualizado) {
        Trailer trailer = trailerRepository.findById(trailerID).orElseThrow(() -> new ResourceNotFoundException(
                "El trailer con el ID " + trailerID + " no existe en la base de datos"));
        if (trailerActualizado.getJuegoId() == null) {
            throw new IllegalArgumentException("Debes seleccionar un juego para el tráiler");
        }
        Juego juego = juegoRepository.findById(trailerActualizado.getJuegoId()).orElseThrow(() -> new IllegalArgumentException("El juego no existe en la base de datos"));
        Trailer existente = trailerRepository.findByJuego_IdJuegoAndDuracionTrailerAndIndieAndPresentadoAndPreshow(trailerActualizado.getJuegoId(), trailerActualizado.getDuracionTrailer(), trailerActualizado.getIndie(), trailerActualizado.getPresentado(), trailerActualizado.getPreshow());
        if (existente != null && !existente.getId_trailer().equals(trailerID)) {
            throw new IllegalArgumentException("Ya existe un tráiler con esos datos");
        }
        trailer.setJuego(juego);
        trailer.setDuracionTrailer(trailerActualizado.getDuracionTrailer());
        trailer.setIndie(trailerActualizado.getIndie());
        trailer.setPresentado(trailerActualizado.getPresentado());
        trailer.setPreshow(trailerActualizado.getPreshow());
        Trailer trailerActualizadoObj = trailerRepository.save(trailer);
        return TrailerMapper.mapToTrailerDto(trailerActualizadoObj);
    }

    @Override
    public void borrarTrailer(Long trailerID) {
        if (!trailerRepository.existsById(trailerID)) {
            throw new ResourceNotFoundException("El trailer con el ID " + trailerID + " no existe en la base de datos");
        }
        trailerRepository.deleteById(trailerID);
    }
}
