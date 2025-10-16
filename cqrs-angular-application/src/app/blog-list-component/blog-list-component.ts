import { Component, OnInit } from '@angular/core';
import { BlogService } from '../services/blog.service';
import { Blog } from '../models/blog.model';
import { MatTableDataSource } from '@angular/material/table';
import { MatDialog } from '@angular/material/dialog';
import { BlogFormComponent } from '../blog-form-component/blog-form-component';
import { Subject, debounceTime, distinctUntilChanged, switchMap, tap } from 'rxjs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule } from '@angular/material/dialog';
import { MatLabel } from '@angular/material/form-field';
import { MatHeaderRowDef, MatRowDef } from '@angular/material/table';
import { CreateBlogRequest, UpdateBlogRequest } from '../models/blog.model';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar'; // Import MatSnackBar

@Component({
  selector: 'app-blog-list',
  templateUrl: './blog-list-component.html',
  styleUrls: ['./blog-list-component.scss'],
  standalone: true,
  imports: [
    CommonModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatTableModule,
    MatIconModule,
    MatDialogModule,
    MatLabel,
    MatHeaderRowDef,
    MatRowDef,
    BlogFormComponent
  ]
})

export class BlogListComponent implements OnInit {
  blogs: Blog[] = [];
  displayedColumns: string[] = ['id', 'name', 'description', 'author', 'imageUrl', 'actions'];
  dataSource = new MatTableDataSource<Blog>(this.blogs);
  searchSubject = new Subject<string>();
  error: any;
 

  constructor(
    private blogService: BlogService,
    public dialog: MatDialog,
    private router: Router,
    private _snackBar: MatSnackBar 
  ) { }

  ngOnInit(): void {
    this.loadBlogs();

    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(term => this.blogService.getBlogByName(term))
    ).subscribe({
      next: (data: Blog[]) => {
        this.blogs = data;
        this.dataSource.data = this.blogs;
      },
      error: (error: any) => {
        console.error('Error searching blogs:', error);
        this.error = error.message || 'Wystąpił błąd podczas wyszukiwania blogów.';
      }
    });
  }

  loadBlogs(): void {
    this.blogService.getAllBlogs().subscribe({
      next: (data: Blog[]) => {
        this.blogs = data;
        this.dataSource.data = this.blogs;
      },
      error: (err: any) => {
        this.error = err.message || 'Wystąpił błąd podczas pobierania blogów.';
        console.error('Error fetching blogs:', err);
      }
    });
  }

  onSearchInput(event: Event): void {
    const searchTerm = (event.target as HTMLInputElement).value;
    this.searchSubject.next(searchTerm);
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(BlogFormComponent, {
      width: '400px',
      data: { isEdit: false }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.createBlog(result);
      }
    });
  }

  openEditDialog(blog: Blog): void {
    const dialogRef = this.dialog.open(BlogFormComponent, {
      width: '400px',
      data: { blog: { ...blog }, isEdit: true }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.updateBlog({ id: result.id, name: result.blogName, description: result.description, author: result.author, imageUrl: result.imgurl });
      }
    });
  }

  createBlog(request: CreateBlogRequest): void {
    if (!request) { return; }
    this.blogService.createBlog(request).pipe(
      tap(() => {
        this.loadBlogs(); 
        this._snackBar.open('Blog został utworzony!', 'Zamknij', { duration: 3000 }); 
      })
    ).subscribe({
      error: (error) => {
        console.error('Error creating blog:', error);
        this.error = error.message || 'Wystąpił błąd podczas tworzenia bloga.';
        this._snackBar.open('Błąd podczas tworzenia bloga.', 'Zamknij', { duration: 3000, panelClass: ['error-snackbar'] }); 
      }
    });
  }

  updateBlog(request: UpdateBlogRequest): void {
    if (!request) { return; }
    this.blogService.updateBlog(request.id, request).pipe(
      tap(() => {
        this.loadBlogs(); 
        this._snackBar.open('Blog został zaktualizowany!', 'Zamknij', { duration: 3000 }); 
      })
    ).subscribe({
      error: (error) => {
        this.error = error.message || 'Wystąpił błąd podczas aktualizacji bloga.';
        this._snackBar.open('Błąd podczas aktualizacji bloga.', 'Zamknij', { duration: 3000, panelClass: ['error-snackbar'] }); 
      }
    });
  }

  deleteBlog(id: number): void {
    if (confirm('Czy na pewno chcesz usunąć ten blog?')) {
      this.blogService.deleteBlog(id).pipe(
        tap(() => {
          this.loadBlogs(); 
          this._snackBar.open('Blog został usunięty!', 'Zamknij', { duration: 3000 }); 
        })
      ).subscribe({
        error: (error) => {
          this.error = error.message || 'Wystąpił błąd podczas usuwania bloga.';
          this._snackBar.open('Błąd podczas usuwania bloga.', 'Zamknij', { duration: 3000, panelClass: ['error-snackbar'] }); 
        }
      });
    }
  }
}