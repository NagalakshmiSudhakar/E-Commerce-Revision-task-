
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { CategoryService } from './category.service';
import { Category, CategoryCreate } from '../models/category';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'https://localhost:7260/api/Category';

  const mockCategory: Category = {
    categoryId: 1,
    categoryName: 'Electronics',
    description: 'Electronic products',
    isActive: true
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CategoryService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all categories', () => {
    service.getAll().subscribe(data => {
      expect(data).toEqual([mockCategory]);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush([mockCategory]);
  });

  it('should fetch category by ID', () => {
    service.getById(1).subscribe(data => {
      expect(data).toEqual(mockCategory);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('GET');
    request.flush(mockCategory);
  });

  it('should create category', () => {
    const newCategory: CategoryCreate = {
      categoryName: 'Books',
      description: 'Reading materials',
      isActive: true
    };

    service.create(newCategory).subscribe(data => {
      expect(data).toEqual(mockCategory);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(newCategory);
    request.flush(mockCategory);
  });

  it('should update category', () => {
    const updatedCategory: CategoryCreate = {
      categoryName: 'Updated Electronics',
      description: 'Updated description',
      isActive: true
    };

    service.update(1, updatedCategory).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updatedCategory);
    request.flush(null);
  });

  it('should delete category', () => {
    service.delete(1).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });
});
