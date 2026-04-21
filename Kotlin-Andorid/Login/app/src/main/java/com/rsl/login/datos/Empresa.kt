package com.rsl.login.datos

class Empresa {
    private  val listaCasos=mutableListOf<Caso>()
    init {
        altaCasos()
    }
    fun getCasos()=listaCasos

    private fun altaCasos() {
        listaCasos.add(Caso("123", "Reclamación", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("124", "Asesoria", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("125", "Estado", "15/12/2025", "", "123456", true))
        listaCasos.add(Caso("126", "Herencias", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("127", "Reclamación", "15/12/2025", "", "123456", true))
        listaCasos.add(Caso("128", "Asesoria", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("129", "Estado", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("130", "Herencias", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("131", "Reclamación", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("132", "Asesoria", "15/12/2025", "", "123456", true))
        listaCasos.add(Caso("133", "Estado", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("134", "Herencias", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("135", "Reclamación", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("136", "Asesoria", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("137", "Estado", "15/12/2025", "", "123456", false))
        listaCasos.add(Caso("138", "Herencias", "15/12/2025", "", "123456", true))
    }
    fun cerrarCaso(caso:Caso): Boolean{
        var resultado=false
        if(!caso.estado){
            val pos=listaCasos.indexOf(Caso(caso.codigo))
            if(pos!=-1){
                val casoCerrado=listaCasos[pos].copy(estado=true)
                listaCasos[pos]=casoCerrado
                resultado=true
            }
        }
        return resultado
    }
    fun actualizarCaso(caso:Caso): Int{
        val pos=listaCasos.indexOf(Caso(caso.codigo))
        if(pos!=-1){
            listaCasos[pos].observaciones=caso.observaciones
            listaCasos[pos].fecha=caso.fecha
            listaCasos[pos].denominacion=caso.denominacion
        }
        return pos
    }
}