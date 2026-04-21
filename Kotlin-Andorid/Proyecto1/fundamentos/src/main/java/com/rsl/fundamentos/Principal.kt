package com.rsl.fundamentos
//En Kotlin no existen datos primitivos todos los datos son objetos
public const val separator="**************************************************************" //Constante global no se puede modificar
fun main(){ //Es igual a public static void main en Java
    //fun=función +nombre() En los parentesis van los parámetros de la función
    //fun topico(identificador:tipo_dato):tipo_dato_devuelve || NO HACEN FALTA LOS : (Unit=void en Java)
    print("hola a todos")
    newTopic("hola Kotlin")
    newTopic("Variables y constantes")
    val a =true //Una vez que se asigna el valor no se puede modfificar
    var ocurre: Boolean
    println("a=$a")
    var b=2
    var x:Int
    x=2
    println("b=$b")
    var objNull:String? //Con ? se intenta evitar que el objeto tenga valor nulo
    objNull=null
    println(objNull)
    var objeto:Any //No se sabe el tipo de dato hasta que le otorgue un valor y en ese momento determinara que tipo de obnjeto es
    newTopic("Funciones")

}
fun newTopic(topic:String){ //El nivel de acceso por defecto es publico || Internal es como de nivel a paquete de Java
    println();
    print("\n $separator $topic $separator \n") //$ = variable1+variable2+
}
