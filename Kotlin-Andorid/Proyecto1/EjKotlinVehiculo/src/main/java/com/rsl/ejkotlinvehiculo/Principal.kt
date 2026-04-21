package com.rsl.ejkotlinvehiculo

fun main(){
    vehiculosNoConst();
    vehiculosConstructor()
    vehiculosHerencia()
}

fun vehiculosHerencia() {
    println("***********************EJERCICIO 3****************************")
    var listaCochesMotos=listOf(
     Coche("Toyota","Corola","rojo",4,5),
    Coche("Seat","Panda","azul",4,4),
     Motocicleta("","","",2,false),
     Motocicleta("","","", 3, true)
    )
    listaCochesMotos.forEach {
        println(it.mostrarDatos())
    }
}

fun vehiculosConstructor() {
    println("***********************EJERCICIO 2****************************")
    var vehiculo1= Vehiculo2("Toyota","Corola","rojo")
    var vehiculo2= Vehiculo2("Seat","Panda","azul")
    var vehiculo3= Vehiculo2("Mitsubishi","Pajero","blanco")
    var vehiculosList=listOf(
        Vehiculo2("Toyota","Corola","rojo"),
        Vehiculo2("Seat","Panda","azul"),
        Vehiculo2("Mitsubishi","Pajero","blanco")
    )
    vehiculosList.forEach {
        println(it)
    }
}

fun vehiculosNoConst() {
   val v1= Vehiculo()
    v1.marca="Toyota"
    v1.modelo="Corola"
    v1.setColor("Rojo")
    val v2= Vehiculo()
    v2.marca="Seat"
    v2.marca="Panda"
    v2.setColor("Azul")
    val v3= Vehiculo()
    v3.marca="Mitsubishi"
    v3.modelo="Pajero"
    v3.setColor("Blanco")
    var vehiculos1=mutableListOf<Vehiculo>(v1,v2,v3)
   // vehiculos1.AddAll(elements=listOf(v1,v2,v3))
    vehiculos1.forEach {
        println(it)
    }
}


