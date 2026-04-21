package com.rsl.proyectoacbd_backend.controller;

import com.rsl.proyectoacbd_backend.dto.JuegoDto;
import com.rsl.proyectoacbd_backend.service.JuegoService;
import lombok.AllArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@AllArgsConstructor
@RestController
@RequestMapping("/api/juegos")
public class JuegoController {
    private JuegoService juegoService;

    //Crear y añadir Juego REST API
    @PostMapping
    public ResponseEntity<JuegoDto> crearJuego(@RequestBody JuegoDto juegoDto) {
        JuegoDto juegoGuardado = juegoService.crearJuego(juegoDto);
        return new ResponseEntity<>(juegoGuardado, HttpStatus.CREATED);
    }

    //Buscar juego por ID
    @GetMapping("{id}")
    public ResponseEntity<JuegoDto> getJuegoPorID(@PathVariable("id") Long juegoID) {
        JuegoDto juegoDto = juegoService.getJuegoPorID(juegoID);
        return ResponseEntity.ok(juegoDto);
    }

    @GetMapping
    //GetAllJuegos REST API
    public ResponseEntity<List<JuegoDto>> getAllJuegos() {
        List<JuegoDto> juegos = juegoService.getAllJuegos();
        return ResponseEntity.ok(juegos);
    }

    //Actualizar Juego RESTAPI
    @PutMapping("{id}")
    public ResponseEntity<JuegoDto> actualizarJuego(@PathVariable("id") Long juegoID,
                                                    @RequestBody JuegoDto juegoActualizado) {
        JuegoDto juegoDto = juegoService.actualizarJuego(juegoID, juegoActualizado);
        return ResponseEntity.ok(juegoDto);
    }

    //Borrar juego REST API
    @DeleteMapping("{id}")
    public ResponseEntity<String> borrarJuego(@PathVariable("id") Long juegoID) {
        juegoService.borrarJuego(juegoID);
        return ResponseEntity.ok("Juego eliminado con éxito.");
    }
    //Buscar juegos por género
    @GetMapping("/genero/{generoId}")
    public ResponseEntity<List<JuegoDto>> getJuegosPorGenero(@PathVariable("generoId") Long generoId){
        List<JuegoDto> juegos= juegoService.getJuegosPorGenero(generoId);
        return ResponseEntity.ok(juegos);
    }
}
