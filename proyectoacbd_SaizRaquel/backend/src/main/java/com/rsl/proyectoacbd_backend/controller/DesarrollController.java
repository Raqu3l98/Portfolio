package com.rsl.proyectoacbd_backend.controller;
import com.rsl.proyectoacbd_backend.dto.DesarrDto;
import com.rsl.proyectoacbd_backend.dto.JuegoDto;
import com.rsl.proyectoacbd_backend.service.DesarrService;
import lombok.AllArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@AllArgsConstructor
@RestController
@RequestMapping("/api/desarrolladoras")

public class DesarrollController {
    private DesarrService desarrService;
    //Crear y añadir Desarrolladora REST API
    @PostMapping
    public ResponseEntity<DesarrDto> crearDesarrolladora(@RequestBody DesarrDto desarrDto) {
        DesarrDto desarrGuardada = desarrService.crearDesarrDto(desarrDto);
        return new ResponseEntity<>(desarrGuardada, HttpStatus.CREATED);
    }

    //Buscar Desarrolladora por ID
    @GetMapping("{id}")
    public ResponseEntity<DesarrDto> getDesarrolladoraPorID(@PathVariable("id") Long desarrolladoraID) {
        DesarrDto desarrDto = desarrService.getDesarrallodoraPorID(desarrolladoraID);
        return ResponseEntity.ok(desarrDto);
    }

    @GetMapping
    //GetAllDesarrolladoras REST API
    public ResponseEntity<List<DesarrDto>> getAllDesarrolladoras() {
        List<DesarrDto> desarrolladoras = desarrService.getAllDesarrallodoras();
        return ResponseEntity.ok(desarrolladoras);
    }

    //Actualizar Desarrolladora RESTAPI
    @PutMapping("{id}")
    public ResponseEntity<DesarrDto> actualizarDesarrolladora(@PathVariable("id") Long desarrolladoraID,
                                                    @RequestBody DesarrDto desarrActualizada) {
        DesarrDto desarrDto = desarrService.actualizarDesarrallodora(desarrolladoraID, desarrActualizada);
        return ResponseEntity.ok(desarrDto);
    }

    //Borrar Desarrolladora REST API
    @DeleteMapping("{id}")
    public ResponseEntity<String> borrarDesarrolladora(@PathVariable("id") Long desarrolladoraID) {
        desarrService.borrarDesarrallodora(desarrolladoraID);
        return ResponseEntity.ok("Desarrolladora eliminada con éxito.");
    }
}
