
import { Component, OnInit, OnDestroy } from '@angular/core';
import { HeaderComponent } from '../header/header';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [HeaderComponent],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class HomeComponent implements OnInit, OnDestroy {
  title = 'Welcome to E-Commerce';
  productName = 'Laptop';
  price = 50000;
  notification = '';

  changeProduct() {
    this.productName = 'Smartphone';
    this.price = 25000;
  }
  ngOnInit(): void {
  console.log('Home component initialized');
}

ngOnDestroy(): void {
  console.log('Home component destroyed');
}
}
