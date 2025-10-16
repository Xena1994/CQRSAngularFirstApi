import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { BlogService } from '../services/blog.service';
import { Blog, CreateBlogRequest, UpdateBlogRequest } from '../models/blog.model';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-blog-form',
  templateUrl: './blog-form-component.html',
  styleUrls: ['./blog-form-component.scss'],
   standalone: true, 
  imports: [
    MatFormFieldModule,
    MatInputModule,
    MatDialogModule,
    MatButtonModule,
    ReactiveFormsModule
  ],
})
export class BlogFormComponent {
  blogForm: FormGroup;
  isEdit: boolean; 

  constructor(
    public dialogRef: MatDialogRef<BlogFormComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { blog?: Blog, isEdit: boolean },
    private blogService: BlogService,
    private fb: FormBuilder
  ) {
    this.isEdit = data.isEdit; 
    this.blogForm = this.fb.group({
      blogName: ['', Validators.required],
      description: ['', Validators.required],
      author: ['', Validators.required],
      imgurl: ['', Validators.required],
    });

    if (this.isEdit && data.blog) {
      this.blogForm.patchValue({
        blogName: data.blog.name,
        description: data.blog.description,
        author: data.blog.author,
        imgurl: data.blog.imageUrl
      });
    }
  }

  onNoClick(): void {
    this.dialogRef.close();
  }
  

  onSubmit(): void {
    if (this.blogForm.valid) {
      const blogData = this.blogForm.value;

      if (this.isEdit && this.data.blog) {
        // Edycja
        const updateRequest: UpdateBlogRequest = {
          id: this.data.blog.id,
          name: blogData.blogName,
          description: blogData.description,
          author : blogData.author,
          imageUrl : blogData.imgurl
        };
        this.blogService.updateBlog(this.data.blog.id, updateRequest).subscribe({
          next: () => {
            this.dialogRef.close(true); 
          },
          error: (error) => {
            console.error('Error updating blog:', error);
           
          }
        });
      } else {
       
        const createRequest: CreateBlogRequest = {
          name: blogData.blogName,
          description: blogData.description,
          author : blogData.author,
          imageUrl : blogData.imgurl
        };
        this.blogService.createBlog(createRequest).subscribe({
          next: () => {
            this.dialogRef.close(true); 
          },
          error: (error) => {
            console.error('Error creating blog:', error);
            
          }
        });
      }
    }
  }
}
