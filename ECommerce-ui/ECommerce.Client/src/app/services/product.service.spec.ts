
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { ProductService } from './product.service';
import { Product, ProductCreate } from '../models/product';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7260/api/Product';

  const mockProduct: Product = {
    productId: 1,
    productName: 'Laptop',
    description: 'Gaming laptop',
    price: 75000,
    categoryId: 1,
    categoryName: 'Electronics',
    isActive: true
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ProductService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all products', () => {
    service.getAll().subscribe(data => {
      expect(data).toEqual([mockProduct]);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush([mockProduct]);
  });

  it('should fetch product by ID', () => {
    service.getById(1).subscribe(data => {
      expect(data).toEqual(mockProduct);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('GET');
    request.flush(mockProduct);
  });

  it('should create product', () => {
    const newProduct: ProductCreate = {
      productName: 'Laptop',
      description: 'Gaming laptop',
      price: 75000,
      categoryId: 1
    };

    service.create(newProduct).subscribe(data => {
      expect(data).toEqual(mockProduct);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(newProduct);
    request.flush(mockProduct);
  });

  it('should update product', () => {
    const updatedProduct = {
      productName: 'Updated Laptop',
      description: 'Updated description',
      price: 80000,
      categoryId: 1,
      isActive: true
    };

    service.update(1, updatedProduct).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updatedProduct);
    request.flush(null);
  });

  it('should delete product', () => {
    service.delete(1).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });
});
