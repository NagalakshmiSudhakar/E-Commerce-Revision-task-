
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  Product,
  ProductCreate
} from '../../models/product';

import { Category } from '../../models/category';
import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class ProductComponent implements OnInit {
  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);

  // Check logged-in user's role
  get isAdmin(): boolean {
    return localStorage.getItem('role') === 'Admin';
  }

  products = signal<Product[]>([]);
  categories = signal<Category[]>([]);

  loading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');
  showForm = signal(false);
  editingProductId = signal<number | null>(null);

  productForm: ProductCreate = {
    productName: '',
    description: '',
    price: 0,
    categoryId: 0
  };

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.productService.getAll().subscribe({
      next: (data) => {
        this.products.set(data);
        this.loading.set(false);
      },
      error: (error) => {
        console.error('Product API error:', error);
        this.errorMessage.set('Failed to load products. Check the API connection.');
        this.loading.set(false);
      }
    });
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (data) => this.categories.set(data),
      error: (error) => {
        console.error('Category API error:', error);
        this.errorMessage.set('Failed to load categories.');
      }
    });
  }

  openAddForm(): void {
    if (!this.isAdmin) return;

    this.resetForm();
    this.showForm.set(true);
  }

  editProduct(product: Product): void {
    if (!this.isAdmin) return;

    this.productForm = {
      productName: product.productName,
      description: product.description,
      price: product.price,
      categoryId: product.categoryId
    };

    this.editingProductId.set(product.productId);
    this.showForm.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  saveProduct(): void {
    if (!this.isAdmin) return;

    const productName = this.productForm.productName.trim();

    if (!productName) {
      this.errorMessage.set('Product name is required.');
      return;
    }

    if (this.productForm.price <= 0) {
      this.errorMessage.set('Price must be greater than zero.');
      return;
    }

    if (!this.productForm.categoryId) {
      this.errorMessage.set('Please select a category.');
      return;
    }

    const productData: ProductCreate = {
      ...this.productForm,
      productName,
      description: this.productForm.description?.trim() || null
    };

    this.errorMessage.set('');
    this.successMessage.set('');

    const id = this.editingProductId();

    if (id !== null) {
      this.productService.update(id, {
        ...productData,
        isActive: this.products().find(p => p.productId === id)?.isActive ?? true
      }).subscribe({
        next: () => {
          this.successMessage.set('Product updated successfully.');
          this.resetForm();
          this.loadProducts();
        },
        error: (error) => {
          console.error('Update product error:', error);
          this.errorMessage.set('Failed to update product.');
        }
      });
    } else {
      this.productService.create(productData).subscribe({
        next: () => {
          this.successMessage.set('Product created successfully.');
          this.resetForm();
          this.loadProducts();
        },
        error: (error) => {
          console.error('Create product error:', error);
          this.errorMessage.set('Failed to create product.');
        }
      });
    }
  }

  deleteProduct(id: number): void {
    if (!this.isAdmin) return;

    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    this.productService.delete(id).subscribe({
      next: () => {
        this.successMessage.set('Product deleted successfully.');
        this.loadProducts();
      },
      error: (error) => {
        console.error('Delete product error:', error);
        this.errorMessage.set('Failed to delete product.');
      }
    });
  }

  cancelForm(): void {
    this.resetForm();
  }

  private resetForm(): void {
    this.productForm = {
      productName: '',
      description: '',
      price: 0,
      categoryId: 0
    };

    this.editingProductId.set(null);
    this.showForm.set(false);
  }
}
