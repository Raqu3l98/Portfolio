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
@Table(name = "tblTrailer")
public class Trailer {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id_trailer;
    @ManyToOne
    @JoinColumn(name = "juego_id", referencedColumnName = "id_juego")
    private Juego juego;
    @Column(name = "duracion_trailer", nullable = false)
    private Double duracionTrailer;
    @Column(name = "es_indie")
    private Boolean indie;
    @Column
    private Boolean presentado;
    @Column
    private Boolean preshow;
    @Column(name = "precio_trailer")
    private Double precioTrailer;

    @PrePersist
    @PreUpdate
    public void calcularPrecio() {
        if (duracionTrailer == null) {
            this.precioTrailer = 0.0;
            return;
        }
        double medioMinuto = Math.ceil(duracionTrailer / 0.5);
        double precio;
        if (preshow != null && preshow) {
            precio = medioMinuto * 200000;
        } else {
            precio = medioMinuto * 500000;
        }
        if (presentado != null && presentado) {
            precio *= 1.5;
        }
        this.precioTrailer = precio;
    }
}
