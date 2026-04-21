package com.rsl.ejkotlinvehiculo

class Motocicleta(marca:String, modelo:String, color: String, val numPuertas: Int, val tieneMaletero: Boolean): VehiculoBase(marca,modelo,color) {
    override fun mostrarDatos(): String {
        return super.mostrarDatos()+", Puertas: $numPuertas, Tiene maletero: $tieneMaletero"
    }
}