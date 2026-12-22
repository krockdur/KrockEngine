using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;


namespace MyMGPixelEngine;
internal abstract class Scene
{
    // Initialisation des variables propres à la scène
    public virtual void Initialize(object payload = null) { }

    // Chargement des ressources (sprites, etc.)
    public virtual void LoadContent() { }

    // Logique de mise à jour (entrées clavier/souris, jeu)
    public virtual void Update(GameTime gameTime, SceneManager sceneManager) { }

    // Dessin des éléments de la scène dans le FrameBuffer
    public virtual void Draw(ref FrameBuffer framebuffer) { }
}

