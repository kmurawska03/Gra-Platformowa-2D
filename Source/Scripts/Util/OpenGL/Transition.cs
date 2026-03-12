using System;
using Godot;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;

namespace ColorCode.Scripts.Util.OpenGL;

public partial class Transition : Node2D
{
    #region Variables
    // Initialization
    public static Transition Instance { get; private set; }
    private bool _initialized;
    
    // Shader
    private int _shaderProgram;
    private int _vao;
    private int _vbo;
    private int _fbo;
    private int _renderTexture;
    
    // Node
    private Sprite2D _sprite;
    private ImageTexture _imageTexture;
    private Vector2I _textureSize = new (1920, 1080);
    
    // Animation control
    public bool IsAnimating;
    private float _animationProgress = 1.0f;
    private float _animationDuration = 1.5f;
    
    private Vector2 _clickPosition = new (0.5f, 0.5f);
    
    // Screenshot texture
    private int _screenshotTexture;
    #endregion
    
    #region Constructor
    public override void _Ready()
    {
        // Assign address of the singleton
        Instance = this;
        
        // Set up context
        GLLoader.LoadBindings(new GodotBindingsContext());
        RenderingServer.FramePostDraw += OnFramePostDraw;
        
        // Get sprite node to display the rendered texture
        _sprite = GetNode<Sprite2D>("ShaderLayer/Shader");
        _sprite.Position = new Vector2(960, 540);
    }

    private void _Initialize()
    {
        if (_initialized) return;

        // Loading shader files
        string vert = _LoadShaderCode("res://Scripts/Util/OpenGL/shader.vert");
        string frag = _LoadShaderCode("res://Scripts/Util/OpenGL/shader.frag");
        
        // Create shaders
        int vs = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vs, vert);
        GL.CompileShader(vs);

        int fs = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fs, frag);
        GL.CompileShader(fs);

        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, vs);
        GL.AttachShader(_shaderProgram, fs);
        GL.LinkProgram(_shaderProgram);

        GL.DeleteShader(vs);
        GL.DeleteShader(fs);
        
        // Full screen quad
        float[] vertices =
        {
            -1.0f, -1.0f,
             1.0f, -1.0f,
             1.0f,  1.0f,
            -1.0f, -1.0f,
             1.0f,  1.0f,
            -1.0f,  1.0f
        };

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsage.StaticDraw);

        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        // Create FBO and texture
        _fbo = GL.GenFramebuffer();
        _renderTexture = GL.GenTexture();
        
        GL.BindTexture(TextureTarget.Texture2d, _renderTexture);
        GL.TexImage2D(TextureTarget.Texture2d, 0, InternalFormat.Rgba, 
                      _textureSize.X, _textureSize.Y, 0, 
                      PixelFormat.Rgba, PixelType.UnsignedByte, IntPtr.Zero);
        GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, _fbo);
        GL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, 
                                TextureTarget.Texture2d, _renderTexture, 0);
        
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        GL.BindTexture(TextureTarget.Texture2d, 0);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        GL.BindVertexArray(0);
        
        _initialized = true;
    }
    #endregion

    #region Main Loop
    public override void _Process(double delta)
    {
        if (!IsAnimating) return;

        _animationProgress += (float)delta / _animationDuration;
        
        if (_animationProgress < 1.0f) return;
        _animationProgress = 1.0f;
        IsAnimating = false;
    }
    #endregion
    
    #region Signals
    public void OnFramePostDraw()
    {
        if (!_initialized) _Initialize();
        
        // Pick FBO and activate shader
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, _fbo);
        GL.Viewport(0, 0, _textureSize.X, _textureSize.Y);
        
        GL.ClearColor(0.0f, 0.0f, 0.0f, 0.0f);
        GL.Clear(ClearBufferMask.ColorBufferBit);
        
        GL.Disable(EnableCap.DepthTest);
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        
        GL.UseProgram(_shaderProgram);
        
        // Bind variables
        int timeLocation = GL.GetUniformLocation(_shaderProgram, "u_time");
        if (timeLocation != -1)
        {
            GL.Uniform1f(timeLocation, Time.GetTicksMsec() / 1000.0f);
        }
        
        int progressLocation = GL.GetUniformLocation(_shaderProgram, "u_progress");
        if (progressLocation != -1)
        {
            GL.Uniform1f(progressLocation, _animationProgress);
        }
        
        int resLocation = GL.GetUniformLocation(_shaderProgram, "u_resolution");
        if (resLocation != -1)
        {
            GL.Uniform2f(resLocation, _textureSize.X, _textureSize.Y);
        }
        
        int clickPosition = GL.GetUniformLocation(_shaderProgram, "u_clickPos");
        if (clickPosition != -1)
        {
            float x = _clickPosition.X/1920;
            float y = (float)(1.0 - (_clickPosition.Y / 1080));
            
            GL.Uniform2f(clickPosition, x, y);
        }
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2d, _screenshotTexture);
        int screenshotLocation = GL.GetUniformLocation(_shaderProgram, "u_screenshot");
        if (screenshotLocation != -1)
        {
            GL.Uniform1i(screenshotLocation, 0);
        }
        
        // Main draw
        GL.BindVertexArray(_vao);
        
        GL.DrawArrays(PrimitiveType.Triangles, 0, 6);
        
        GL.BindVertexArray(0);
        GL.UseProgram(0);
        
        // Read pixels and update Godot texture
        byte[] pixels = new byte[_textureSize.X * _textureSize.Y * 4];
        GL.ReadPixels(0, 0, _textureSize.X, _textureSize.Y, PixelFormat.Rgba, PixelType.UnsignedByte, pixels);
        
        // Create/update ImageTexture
        if (_imageTexture == null)
        {
            var image = Image.CreateFromData(_textureSize.X, _textureSize.Y, false, Image.Format.Rgba8, pixels);
            image.FlipY();
            _imageTexture = ImageTexture.CreateFromImage(image);
            _sprite.Texture = _imageTexture;
        }
        else
        {
            var image = Image.CreateFromData(_textureSize.X, _textureSize.Y, false, Image.Format.Rgba8, pixels);
            image.FlipY();
            _imageTexture.Update(image);
        }
        
        // Restore state
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
    }
    
    public override void _ExitTree()
    {
        if (_initialized)
        {
            GL.DeleteFramebuffer(_fbo);
            GL.DeleteTexture(_renderTexture);
            GL.DeleteVertexArray(_vao);
            GL.DeleteBuffer(_vbo);
            GL.DeleteProgram(_shaderProgram);
            
            if (_screenshotTexture != 0)
            {
                GL.DeleteTexture(_screenshotTexture);
            }
        }
        
        RenderingServer.FramePostDraw -= OnFramePostDraw;
    }
    #endregion
    
    #region Functions
    public void StartAnimation()
    {
        CaptureScreenshot();
        _clickPosition = GetViewport().GetMousePosition();
        _animationProgress = 0.0f;
        IsAnimating = true;
    }
    
    private void CaptureScreenshot()
    {
        var viewport = GetViewport();
        var screenshot = viewport.GetTexture().GetImage();
        
        // Create OpenGL texture
        if (_screenshotTexture == 0)
        {
            _screenshotTexture = GL.GenTexture();
        }
        
        GL.BindTexture(TextureTarget.Texture2d, _screenshotTexture);
        
        // Upload image data to OpenGL
        var data = screenshot.GetData();
        
        GL.TexImage2D(TextureTarget.Texture2d, 0, InternalFormat.Rgba,
            screenshot.GetWidth(), screenshot.GetHeight(), 0,
            PixelFormat.Rgba, PixelType.UnsignedByte, data);
        
        GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
        GL.TexParameteri(TextureTarget.Texture2d, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);
        
        GL.BindTexture(TextureTarget.Texture2d, 0);
    }
    

    private string _LoadShaderCode(string filePath)
    {
        return FileAccess.Open(filePath, FileAccess.ModeFlags.Read).GetAsText();
    }
    
    #endregion
}