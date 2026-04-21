package com.rsl.ejkotlinvehiculo

class Coche(marca:String, modelo:String, color: String, val numPuertas: Int, val numPlazas: Int): VehiculoBase(marca,modelo,color)
{
    override fun mostrarDatos(): String {
        return super.mostrarDatos()+", Puertas: $numPuertas, Plazas: $numPlazas"
    }

}