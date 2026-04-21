package com.rsl.login.datos

interface Evento {
    fun pulsacionCorta(caso:Caso)
    fun pulsacionLarga(caso:Caso)
}