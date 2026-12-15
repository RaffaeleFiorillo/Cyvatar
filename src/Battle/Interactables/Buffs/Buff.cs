using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Cyvatar.src.Battle.Interactables.Buffs
{
    public abstract class Buff : Interactable
    {
        /// <summary>
        /// Base folder where the Interactable' images can be found.
        /// </summary>
        protected readonly string _baseImagePath = Path.Combine("Battle", "Buffs");
    }
}