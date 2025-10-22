using KronbarAPI.Data;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KronbarAPI.Models;
using KronbarAPI.Models.DTO;

namespace KronbarAPI.Services
{
    public interface IPostService
    {
        Task<Post> CreatePostAsync(PostRegisterModel post);
        Task<PostDTO> GetPostAsync(int id);
        Task<List<PostDTO>> AllPostsAsync(Priviledge userPrivilege);
        Task<Post> UpdatePostAsync(int id, UpdatePostModel updatePostModel);
        Task<bool> DeletePostAsync(int id);
        Task<List<PostDTO>> GetPostsByCategoryAsync(PostCategory category);
    }

    public class PostService : IPostService
    {
        private readonly KronbarContext _context;

        public PostService(KronbarContext context)
        {
            _context = context;
        }

        public async Task<Post> CreatePostAsync(PostRegisterModel createPostModel)
        {
            var post = new Post
            {
                Text = createPostModel.Text,
                Date = DateTime.Now,
                Visibility = createPostModel.Visibility,
                Title = createPostModel.Title,
                Category = createPostModel.Category,
                Poster = createPostModel.PosterPhone
            };

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
            return post;
        }
        public async Task<PostDTO> GetPostAsync(int postId)
        {
            var post = await _context.Posts
                .Include(p => p.ThePoster)
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                return null;
            }

            return new PostDTO
            {
                Id = post.Id,
                Date = post.Date,
                Title = post.Title,
                Text = post.Text,
                Visibility = post.Visibility,
                Category = post.Category,
                Poster = new PostUserDTO
                {
                    name = post.ThePoster.Name,
                    phone = post.ThePoster.Phone
                }
            };
        }

        public async Task<List<PostDTO>> AllPostsAsync(Priviledge userPrivilege)
        {
            Console.WriteLine($"AllPostsAsync called with userPrivilege: {userPrivilege}");
    
            var query = _context.Posts
                .Include(p => p.ThePoster)
                .AsQueryable();

            if (userPrivilege < Priviledge.SuperUser)
            {
                Console.WriteLine("Applying category-based filtering for non-SuperUser");
        
                var restrictedCategories = new[] { 
                    PostCategory.Economy,      
                    PostCategory.Meetings,
                    PostCategory.Kaffee
                };
            
                query = query.Where(p => !restrictedCategories.Contains(p.Category));
            }
            else
            {
                Console.WriteLine("No filtering applied - SuperUser detected");
            }

            var posts = await query
                .Select(p => new PostDTO
                {
                    Id = p.Id,
                    Date = p.Date,
                    Poster = new PostUserDTO
                    {
                        name = p.ThePoster.Name,
                        phone = p.ThePoster.Phone
                    },
                    Visibility = p.Visibility,
                    Title = p.Title,
                    Text = p.Text,
                    Category = p.Category
                })
                .OrderByDescending(p => p.Date)
                .ToListAsync();
    
            Console.WriteLine($"Returning {posts.Count} posts");
            return posts;
        }
        public async Task<Post> UpdatePostAsync(int id,UpdatePostModel updatedPostModel)
        {
            var existingPost = await _context.Posts.FindAsync(id);
            if (existingPost == null)
            {
                throw new KeyNotFoundException("Post not found");
            }

            existingPost.Text = updatedPostModel.Text;
            existingPost.Date = updatedPostModel.Date;
            existingPost.Visibility = updatedPostModel.Visibility;
            existingPost.Title = updatedPostModel.Title;
            existingPost.Category = updatedPostModel.Category;

            _context.Posts.Update(existingPost);
            await _context.SaveChangesAsync();
            return existingPost;
        }
        public async Task<bool> DeletePostAsync(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null)
            {
                return false;
            }

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<PostDTO>> GetPostsByCategoryAsync(PostCategory category)
        {
            var posts = await _context.Posts
                .Include(p => p.ThePoster)
                .Where(p => p.Category == category)
                .Select(p => new PostDTO
                {
                    Id = p.Id,
                    Date = p.Date,
                    Poster = new PostUserDTO
                    {
                        name = p.ThePoster.Name,
                        phone = p.ThePoster.Phone
                    },
                    Visibility = p.Visibility,
                    Title = p.Title,
                    Text = p.Text,
                    Category = p.Category
                })
                .OrderByDescending(p => p.Date)
                .ToListAsync();
            return posts;
        }
    }
}
