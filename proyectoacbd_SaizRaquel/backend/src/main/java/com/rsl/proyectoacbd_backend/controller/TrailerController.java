package com.rsl.proyectoacbd_backend.controller;

import com.rsl.proyectoacbd_backend.dto.TrailerDto;
import com.rsl.proyectoacbd_backend.service.TrailerService;
import lombok.AllArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@AllArgsConstructor
@RestController
@RequestMapping("/api/trailers")
public class TrailerController {

    private TrailerService trailerService;

    // Crear y añadir Trailer REST API
    @PostMapping
    public ResponseEntity<TrailerDto> crearTrailer(@RequestBody TrailerDto trailerDto) {
        TrailerDto trailerGuardado = trailerService.crearTrailer(trailerDto);
        return new ResponseEntity<>(trailerGuardado, HttpStatus.CREATED);
    }

    // Buscar trailer por ID
    @GetMapping("{id}")
    public ResponseEntity<TrailerDto> getJTrailerPorID(@PathVariable("id") Long trailerID) {
        TrailerDto trailerDto = trailerService.getTrailerPorID(trailerID);
        return ResponseEntity.ok(trailerDto);
    }

    @GetMapping
    // GetAllTrailers REST API
    public ResponseEntity<List<TrailerDto>> getAllTrailers() {
        List<TrailerDto> trailers = trailerService.getAllTrailers();
        return ResponseEntity.ok(trailers);
    }

    // Actualizar Trailer RESTAPI
    @PutMapping("{id}")
    public ResponseEntity<TrailerDto> actualizarTrailer(@PathVariable("id") Long trailerID,
            @RequestBody TrailerDto trailerActualizado) {
        TrailerDto trailerDto = trailerService.actualizarTrailer(trailerID, trailerActualizado);
        return ResponseEntity.ok(trailerDto);
    }

    // Borrar Trailer REST API
    @DeleteMapping("{id}")
    public ResponseEntity<String> borrarTrailer(@PathVariable("id") Long trailerID) {
        trailerService.borrarTrailer(trailerID);
        return ResponseEntity.ok("Trailer eliminado con éxito.");
    }
}
