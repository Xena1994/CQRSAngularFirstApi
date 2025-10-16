import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { Blog, CreateBlogRequest, UpdateBlogRequest } from '../models/blog.model';

@Injectable({
  providedIn: 'root'
})
export class BlogService {
  private apiUrl = 'https://localhost:7187/api/Blog';

  constructor(private http: HttpClient) { }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'Wystąpił błąd.';

    if (error.error instanceof Error) {
     
      errorMessage = `Błąd: ${error.error.message}`;
    } else if (error.error) {
      
      if (typeof error.error === 'string') {
       
        errorMessage = `Błąd serwera: ${error.error}`;
      } else if (typeof error.error === 'object' && error.error !== null) {
        
         errorMessage = `Błąd serwera: ${JSON.stringify(error.error)}`;
      } else {
       
        errorMessage = `Błąd: ${error.message}`;
      }
    }
    else {
      errorMessage = `Kod błędu: ${error.status}, Treść: ${error.message}`;
    }


    console.error(errorMessage);
    return throwError(() => new Error(errorMessage));
  }

  getAllBlogs(): Observable<Blog[]> {
    return this.http.get<Blog[]>(`${this.apiUrl}/all`)
      .pipe(
        catchError(this.handleError)
      );
  }

  getBlogById(id: number): Observable<Blog> {
    return this.http.get<Blog>(`${this.apiUrl}/byID?id=${id}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  getBlogByName(name: string): Observable<Blog[]> {
    return this.http.get<Blog[]>(`${this.apiUrl}/byName?BlogName=${name}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  createBlog(blog: CreateBlogRequest): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/addNew`, blog)
      .pipe(
        catchError(this.handleError)
      );
  }

  updateBlog(id: number, blog: UpdateBlogRequest): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/Update?id=${id}`, blog)
      .pipe(
        catchError(this.handleError)
      );
  }

  deleteBlog(id: number): Observable<number> {
    return this.http.delete<number>(`${this.apiUrl}/Delete?id=${id}`)
      .pipe(
        catchError(this.handleError)
      );
  }
}
