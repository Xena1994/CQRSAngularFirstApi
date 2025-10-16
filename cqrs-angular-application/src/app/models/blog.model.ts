export interface Blog {
  id: number;
  name: string; 
  description: string;
  author: string;  
  imageUrl: string; 
}

export interface CreateBlogRequest {
  name: string;
  description: string;
  author: string;
  imageUrl: string;
}

export interface UpdateBlogRequest {
  id: number;
  name: string;
  description: string;
  author: string;
  imageUrl: string;
}