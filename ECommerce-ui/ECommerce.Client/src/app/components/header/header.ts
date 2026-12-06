
import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class HeaderComponent {
  @Input() message = '';

  @Output() notify = new EventEmitter<string>();

  sendMessage() {
    this.notify.emit('Message received from Header!');
  }
}
