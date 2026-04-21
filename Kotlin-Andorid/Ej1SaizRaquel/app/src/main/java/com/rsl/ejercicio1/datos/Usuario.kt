package com.rsl.ejercicio1.datos

data class Usuario(var login: String, var contra:String, var tipo:Int=0){
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Usuario

        if (login != other.login) return false
        if (contra != other.contra) return false

        return true
    }

    override fun hashCode(): Int {
        var result = login.hashCode()
        result = 31 * result + contra.hashCode()
        return result
    }
}
