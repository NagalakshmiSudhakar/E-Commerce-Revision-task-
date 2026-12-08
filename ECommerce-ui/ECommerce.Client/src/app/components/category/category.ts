
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Category, CategoryCreate } from '../../models/category';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-category',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './category.html',
  styleUrl: './category.css'
})
export class CategoryComponent implements OnInit {
  private categoryService = inject(CategoryService);

  categories = signal<Category[]>([]);
  loading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');
  showForm = signal(false);
  editingCategoryId = signal<number | null>(null);

  categoryForm: CategoryCreate = {
    categoryName: '',
    description: '',
    isActive: true
  };

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.loading.set(true);
    this.errorMessage.set('');

    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories.set(data);
        this.loading.set(false);
      },
      error: (error) => {
        console.error('Category API error:', error);
        this.errorMessage.set('Failed to load categories. Check the API connection.');
        this.loading.set(false);
      }
    });
  }

  openAddForm(): void {
    this.resetForm();
    this.showForm.set(true);
  }

  editCategory(category: Category): void {
    this.categoryForm = {
      categoryName: category.categoryName,
      description: category.description,
      isActive: category.isActive
    };

    this.editingCategoryId.set(category.categoryId);
    this.showForm.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  saveCategory(): void {
    const categoryName = this.categoryForm.categoryName.trim();

    if (!categoryName) {
      this.errorMessage.set('Category name is required.');
      return;
    }

    const categoryData: CategoryCreate = {
      ...this.categoryForm,
      categoryName,
      description: this.categoryForm.description?.trim() || null
    };

    this.errorMessage.set('');
    this.successMessage.set('');

    const id = this.editingCategoryId();

    if (id !== null) {
      this.categoryService.update(id, categoryData).subscribe({
        next: () => {
          this.successMessage.set('Category updated successfully.');
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          console.error('Update category error:', error);
          this.errorMessage.set('Failed to update category.');
        }
      });
    } else {
      this.categoryService.create(categoryData).subscribe({
        next: () => {
          this.successMessage.set('Category created successfully.');
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          console.error('Create category error:', error);
          this.errorMessage.set('Failed to create category.');
        }
      });
    }
  }

  deleteCategory(id: number): void {
    if (!confirm('Are you sure you want to delete this category?')) {
      return;
    }

    this.categoryService.delete(id).subscribe({
      next: () => {
        this.successMessage.set('Category deleted successfully.');
        this.loadCategories();
      },
      error: (error) => {
        console.error('Delete category error:', error);
        this.errorMessage.set('Failed to delete category.');
      }
    });
  }

  cancelForm(): void {
    this.resetForm();
  }

  private resetForm(): void {
    this.categoryForm = {
      categoryName: '',
      description: '',
      isActive: true
    };

    this.editingCategoryId.set(null);
    this.showForm.set(false);
  }
}
