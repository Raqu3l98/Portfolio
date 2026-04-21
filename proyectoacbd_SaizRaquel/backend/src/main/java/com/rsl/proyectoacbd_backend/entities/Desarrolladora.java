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
@Table(name="tblDesarrolladora")
public class Desarrolladora {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id_desarrolladora;
    @Column(name="nombre_desarr",nullable = false)
    private String nombreDesarr;
    @Column(name="pais_desarr")
    private String paisDesarr;
}
