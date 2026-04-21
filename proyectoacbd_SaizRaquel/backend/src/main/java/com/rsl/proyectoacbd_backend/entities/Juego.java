package com.rsl.proyectoacbd_backend.entities;

import jakarta.persistence.*;
import lombok.AllArgsConstructor;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;


@Getter
@Setter
@NoArgsConstructor
@AllArgsConstructor
@Entity
@Table(name="tblJuego")
public class Juego {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name="id_juego")//Autoincremental
    private Long idJuego;
    @Column(name="titulo_juego", nullable = false)
    private String titulo;
    @ManyToOne
    @JoinColumn(name="genero_juego", referencedColumnName = "id_genero")
    private Genero genero;
    @ManyToOne
    @JoinColumn(name="desarr_juego", referencedColumnName = "id_desarrolladora")
    private Desarrolladora desarrolladora;


}
