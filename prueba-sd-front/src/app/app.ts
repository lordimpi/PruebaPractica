import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Usuarios } from "./components/usuarios/usuarios";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Usuarios],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('prueba-sd-front');
}
