package com.rsl.fundamentos

fun main(){
    newTopic("Colecciones")
    newTopic("Solo lectura")
    val frutaList=listOf("Manzana", "Banana","Uva", "Lima") //Colección inmutable
    val posicion=(0..frutaList.size-1).random();
    println(frutaList.get(posicion))

    println("Index de Uva es ${frutaList.indexOf("Uva")}")
    newTopic("Mutable List")
    val myUser(0,"mari,"pardo,Group.FAMILY.ordinal)
    val bro2=myUser.copy(1,"pepe")

    val friend=bro2.copy(id=2,group=Group.FRIENDS.ordinal)
    val userList=mutableListOf(myUser,bro2)
    val userList =mutableListOf( myUser,bro2)
    println ( userList) userList.add(friend)
    println ( userList) userList.remove(bro2)
    println(userList)
    val userSelectedList= mutableListOf<User>()
    println(userSelectedList)
    userSelectedList.add(myUser)
    userSelectedList.set(0,bro2)
    println(userSelectedList)
    userSelectedList.add(myUser)
    userSelectedList.add(myUser)
    println(userSelectedList)

    newTopic("Mapa")
    val userMap=mutableMapOf<Int,User>()

}