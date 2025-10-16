import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { BlogListComponent } from './blog-list-component/blog-list-component';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-root',
   standalone: true,
  imports: [RouterOutlet, BlogListComponent, MatToolbarModule, MatIconModule, MatButtonModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('cqrs-angular-application');
}
