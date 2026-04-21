package com.rsl.ejkotlinvehiculo

 class Vehiculo2(val marca:String,val modelo:String,val color: String) {
   /* var marca: String
    var modelo: String
    var color: String

    fun init() {
        this.marca = marca
        this.color = color
        this.modelo = modelo
    }*/
    override  fun toString():String{
        val m=if(marca.isEmpty())"Vacío" else marca
        val mod=if(modelo.isEmpty())"Vacío" else modelo
        val c=if(color.isEmpty())"Vacío" else color
        return "Marca: ${m},Modelo:${mod},Color:${c}"
    }
}