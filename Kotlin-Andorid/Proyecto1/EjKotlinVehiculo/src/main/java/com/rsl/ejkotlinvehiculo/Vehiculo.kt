package com.rsl.ejkotlinvehiculo

class Vehiculo {
    var marca: String=""
        get() {
            return "$field"
        }
        set(value) {
            field=if(value.isEmpty())"Vacío" else value
        }
    var modelo: String=""
        get() {
            return "$field"
        }
        set(value) {
            field=if(value.isEmpty())"Vacío" else value
        }
   /* var color: String=""
        get() {
            return "$field"
        }
        set(value) {
            field=if(value.isEmpty())"Vacío" else value
        }*/
private var color:String=""
    fun getColor():String = if(color.isEmpty()) "Vacío" else color
    fun setColor(value: String){color=value}
    override  fun toString():String{
        return "Marca: ${marca},Modelo:${modelo},Color:${color}"
    }
}