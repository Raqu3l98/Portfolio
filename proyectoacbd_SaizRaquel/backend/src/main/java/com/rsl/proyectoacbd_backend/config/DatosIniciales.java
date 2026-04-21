package com.rsl.proyectoacbd_backend.config;

import com.rsl.proyectoacbd_backend.entities.Desarrolladora;
import com.rsl.proyectoacbd_backend.entities.Genero;
import com.rsl.proyectoacbd_backend.repository.DesarrRepository;
import com.rsl.proyectoacbd_backend.repository.GeneroRepository;
import lombok.AllArgsConstructor;
import org.springframework.boot.CommandLineRunner;
import org.springframework.stereotype.Component;

import java.util.Arrays;

@Component
@AllArgsConstructor
public class DatosIniciales implements CommandLineRunner {

    private GeneroRepository generoRepository;
    private DesarrRepository desarrRepository;

    @Override
    public void run(String... args) throws Exception {
        if (generoRepository.count() == 0) {
            cargarGeneros();
            System.out.println("Cargando géneros");
        }
        if (desarrRepository.count() == 0) {
            cargarDesarrolladoras();
            System.out.println("Cargando desarrolladoras");
        }
    }

    private void cargarGeneros() {
        Genero accion = new Genero(null, "Acción");
        Genero aventura = new Genero(null, "Aventura");
        Genero rpg = new Genero(null, "RPG");
        Genero estrategia = new Genero(null, "Estrategia");
        Genero plataformas = new Genero(null, "Plataformas");
        Genero deportes = new Genero(null, "Deportes");
        Genero carreras = new Genero(null, "Carreras");
        Genero shooter = new Genero(null, "Shooter");
        Genero metroidvania = new Genero(null, "Metroidvania");
        Genero roguelike = new Genero(null, "Roguelike");
        Genero simulacion = new Genero(null, "Simulación");
        Genero lucha = new Genero(null, "Lucha");
        Genero puzzle = new Genero(null, "Puzzle");
        Genero terror = new Genero(null, "Terror");
        Genero vr = new Genero(null, "Realidad Virtual");

        generoRepository.saveAll(Arrays.asList(accion, aventura, rpg, estrategia, plataformas, deportes, carreras,
                shooter, metroidvania, roguelike, simulacion, lucha, puzzle, terror, vr));

    }

    private void cargarDesarrolladoras() {
        // Desarrolladoras de juegos en Game Awards 2025

        // GOTY 2025 - GANADOR
        Desarrolladora sandfall = new Desarrolladora(null, "Sandfall Interactive", "Francia");

        // GOTY 2025 - Nominados
        Desarrolladora kojimaProductions = new Desarrolladora(null, "Kojima Productions", "Japón");
        Desarrolladora nintendoEPD = new Desarrolladora(null, "Nintendo EPD", "Japón");
        Desarrolladora supergiant = new Desarrolladora(null, "Supergiant Games", "Estados Unidos");
        Desarrolladora teamCherry = new Desarrolladora(null, "Team Cherry", "Australia");
        Desarrolladora warhorse = new Desarrolladora(null, "Warhorse Studios", "República Checa");

        // Otros nominados destacados
        Desarrolladora sonyInteractive = new Desarrolladora(null, "Sony Interactive Entertainment", "Japón");
        Desarrolladora suckerPunch = new Desarrolladora(null, "Sucker Punch Productions", "Estados Unidos");
        Desarrolladora hazelight = new Desarrolladora(null, "Hazelight Studios", "Suecia");
        Desarrolladora ea = new Desarrolladora(null, "Electronic Arts", "Estados Unidos");
        Desarrolladora dice = new Desarrolladora(null, "DICE", "Suecia");
        Desarrolladora nintendo = new Desarrolladora(null, "Nintendo", "Japón");
        Desarrolladora squareEnix = new Desarrolladora(null, "Square Enix", "Japón");
        Desarrolladora larian = new Desarrolladora(null, "Larian Studios", "Bélgica");
        Desarrolladora moonhoodStudios = new Desarrolladora(null, "Moonhood Studios", "Estados Unidos");
        Desarrolladora cygames = new Desarrolladora(null, "Cygames", "Japón");
        Desarrolladora kuro = new Desarrolladora(null, "Kuro Games", "China");
        Desarrolladora capcom = new Desarrolladora(null, "Capcom", "Japón");
        Desarrolladora sega = new Desarrolladora(null, "Sega", "Japón");
        Desarrolladora atlus = new Desarrolladora(null, "Atlus", "Japón");

        // Desarrolladoras indies destacadas
        Desarrolladora agregateGames = new Desarrolladora(null, "Aggregate Games", "Ecuador");
        Desarrolladora arcanautStudios = new Desarrolladora(null, "Arcanaut Studios", "Estados Unidos");
        Desarrolladora teamMeat = new Desarrolladora(null, "Team Meat", "Estados Unidos");
        Desarrolladora remedy = new Desarrolladora(null, "Remedy Entertainment", "Finlandia");

        // Guardar todas con una sola transacción
        desarrRepository.saveAll(Arrays.asList(sandfall, kojimaProductions, nintendoEPD, supergiant, teamCherry,
                warhorse, sonyInteractive, suckerPunch, hazelight, ea, dice, nintendo, squareEnix, larian,
                moonhoodStudios, cygames, kuro, capcom, sega, atlus, agregateGames, arcanautStudios, teamMeat, remedy));
    }

}
