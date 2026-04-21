package com.rsl.proyectoacbd_backend.controller;
import com.rsl.proyectoacbd_backend.dto.GeneroDto;
import com.rsl.proyectoacbd_backend.service.GeneroService;
import lombok.AllArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@AllArgsConstructor
@RestController
@RequestMapping("/api/generos")
public class GeneroController {
    private GeneroService generoService;
    //Crear y añadir generos REST API
    @PostMapping
    public ResponseEntity<GeneroDto> crearGenero(@RequestBody GeneroDto generoDto) {
        GeneroDto generoGuardado = generoService.crearGenero(generoDto);
        return new ResponseEntity<>(generoGuardado, HttpStatus.CREATED);
    }

    //Buscar genero por ID
    @GetMapping("{id}")
    public ResponseEntity<GeneroDto> getGeneroPorID(@PathVariable("id") Long generoID) {
        GeneroDto generoDto = generoService.getGeneroPorID(generoID);
        return ResponseEntity.ok(generoDto);
    }

    @GetMapping
    //GetAllGeneros REST API
    public ResponseEntity<List<GeneroDto>> getAllGeneros() {
        List<GeneroDto> generos = generoService.getAllGeneros();
        return ResponseEntity.ok(generos);
    }

    //Actualizar genero RESTAPI
    @PutMapping("{id}")
    public ResponseEntity<GeneroDto> actualizarGenero(@PathVariable("id") Long generoID,
                                                    @RequestBody GeneroDto generoActualizado) {
        GeneroDto generoDto = generoService.actualizarGenero(generoID, generoActualizado);
        return ResponseEntity.ok(generoDto);
    }

    //Borrar genero REST API
    @DeleteMapping("{id}")
    public ResponseEntity<String> borrarGenero(@PathVariable("id") Long generoID) {
        generoService.borrarGenero(generoID);
        return ResponseEntity.ok("Género eliminado con éxito.");
    }
}
