package com.rsl.fundamentos

import java.lang.Integer.sum
import kotlin.math.abs

fun main(){
    newTopic("Distintas variables")
    showProduct("Soda","10%","Navidad")
    showProduct("Pan")
    showProduct("Caramelo", "15%")
    showProduct("Zumo",vigencia="15 de marzo")
    showProduct(vigencia = "Navidad",name="Patatas", promo = "Campaña")

    newTopic("Valores por defecto vararg")
    println("============================")
    numeroVariable("Pepe")
    println("============================")
    numeroVariable("Pepe","Juan")
    println("============================")
    numeroVariable("Pepe","Juan","Luis")

    newTopic("Infix")
    val a =2
    val b=3
    println("$a+$b=${sum(a,b)}")
    println("$a-$b=${resta(a,b)}")
    val c=-3
    println(c enableAbs(false)) //No hace falta el punto para llamar el metodo
    println("$a +$c=${sum(a,b=c)}")
    println("$a +$c=${sum(a,b=c.enableAbs(true))}")
}


fun sum(a:Int, b:Int):Int{
    return a+b
}
fun sum2(a:Int,b:Int)=a+b
fun resta(a:Int, b:Int):Int{
    return a-b
}
infix fun Int.enableAbs(enable: Boolean)=if(enable)abs(n=this)else this //Las funciones infix sirven para adscribir funciones a una clase en un momento concreto, sin embargo solo pueden recibir un objeto, que no puede ser variable
fun numeroVariable(vararg nombres: String){ //Las variables con el modificador varag significan que estas variables no se sabe que numero de estos va a haber en la lista||Suelen ir en último lugar
    var i:Int
    var numeroElementos=nombres.size
    for(i in 0 .. numeroElementos-1) //Recorre i mientras sea más pequeño o igual con .. que el numero de elementos
        println(nombres[i])
    println("============================")
for (i in 0 until numeroElementos){ //Recorre i mientras sea más pequeño  con until que el numero de elementos
    println(nombres[i])
}
    println("============================")
   for(nombre in nombres){
    println(nombre)
    }
}
fun showProduct(name: String,promo:String="Sin promoción",vigencia:String="Agotar existencias"){ //Se puede declarar variables que tengan un valor por defectos para no tener que hacer distintos metodos dependiendo de lo que pase al llamarlo
    println("$name = $promo hasta $vigencia")
}
//When funciona igual que switch pero es más fexible diapositiva 8