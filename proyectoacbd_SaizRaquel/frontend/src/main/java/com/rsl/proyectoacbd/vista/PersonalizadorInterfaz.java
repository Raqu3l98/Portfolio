package com.rsl.proyectoacbd.vista;

import javax.swing.*;
import javax.swing.border.TitledBorder;
import java.awt.Color;

public final class PersonalizadorInterfaz {

    public static void personalizarBotonAnnadir(JButton boton) {
        boton.setBackground(ConstantesInterfaz.COLOR_BOTON_ANNADIR);
        boton.setForeground(Color.WHITE);
        boton.setFocusPainted(false);
        boton.setFont(ConstantesInterfaz.FUENTE_BOTON);
        boton.setBorder(BorderFactory.createCompoundBorder(
                BorderFactory.createLineBorder(ConstantesInterfaz.COLOR_BOTON_ANNADIR_BORDE, 1),
                BorderFactory.createEmptyBorder(8, 15, 8, 15)));
    }

    public static void personalizarBotonEliminar(JButton boton) {
        boton.setBackground(ConstantesInterfaz.COLOR_BOTON_ELIMINAR);
        boton.setForeground(Color.WHITE);
        boton.setFocusPainted(false);
        boton.setFont(ConstantesInterfaz.FUENTE_BOTON);
        boton.setBorder(BorderFactory.createCompoundBorder(
                BorderFactory.createLineBorder(ConstantesInterfaz.COLOR_BOTON_ELIMINAR_BORDE, 1),
                BorderFactory.createEmptyBorder(8, 15, 8, 15)));
    }

    public static void personalizarBotonReset(JButton boton) {
        boton.setBackground(ConstantesInterfaz.COLOR_BOTON_RESET);
        boton.setForeground(Color.WHITE);
        boton.setFocusPainted(false);
        boton.setFont(ConstantesInterfaz.FUENTE_BOTON);
        boton.setBorder(BorderFactory.createCompoundBorder(
                BorderFactory.createLineBorder(ConstantesInterfaz.COLOR_BOTON_RESET_BORDE, 1),
                BorderFactory.createEmptyBorder(8, 15, 8, 15)));
    }

    public static void configurarScrollPane(JScrollPane scrollPane) {
        scrollPane.setBorder(BorderFactory.createLineBorder(ConstantesInterfaz.COLOR_BORDE_LISTA, 1));
        scrollPane.getViewport().setBackground(Color.WHITE);
    }

    public static void personalizarCampoTexto(JTextField campo) {
        campo.setBorder(BorderFactory.createCompoundBorder(
                BorderFactory.createLineBorder(ConstantesInterfaz.COLOR_BORDE_LISTA, 1),
                BorderFactory.createEmptyBorder(5, 8, 5, 8)));
        campo.setFont(ConstantesInterfaz.FUENTE_CAMPO_TEXTO);
    }

    public static void aplicarBordePanel(JPanel panel, String titulo) {
        TitledBorder border = BorderFactory.createTitledBorder(
                BorderFactory.createLineBorder(ConstantesInterfaz.COLOR_BORDE_PANEL, 1),
                titulo,
                TitledBorder.LEFT,
                TitledBorder.TOP,
                ConstantesInterfaz.FUENTE_TITULO_PANEL,
                ConstantesInterfaz.COLOR_TITULO_PANEL);
        panel.setBorder(border);
    }

    public static void aplicarPaddingPanel(JPanel panel) {
        panel.setBorder(BorderFactory.createCompoundBorder(
                panel.getBorder(),
                BorderFactory.createEmptyBorder(10, 10, 10, 10)));
    }

    public static void personalizarLista(JList<?> lista) {
        lista.setBorder(BorderFactory.createLineBorder(ConstantesInterfaz.COLOR_BORDE_LISTA, 1));
    }

    private PersonalizadorInterfaz() {}
}
