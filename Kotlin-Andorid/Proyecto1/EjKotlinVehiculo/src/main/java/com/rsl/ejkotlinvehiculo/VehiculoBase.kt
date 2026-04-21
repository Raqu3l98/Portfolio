package com.rsl.ejkotlinvehiculo

open class VehiculoBase(val marca:String,val modelo:String,val color: String) {
    open  fun mostrarDatos():String{
        val m=if(marca.isEmpty())"Vacío" else marca
        val mod=if(modelo.isEmpty())"Vacío" else modelo
        val c=if(color.isEmpty())"Vacío" else color
        return "Marca: $m,Modelo:$mod,Color:$c"
    }
}