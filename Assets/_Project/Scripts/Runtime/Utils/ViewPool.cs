using System.Collections.Generic;
using UnityEngine;

namespace MautKaKuva.Utils
{
    public sealed class ViewPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform parent;
        private readonly Stack<T> free = new Stack<T>();

        public ViewPool(T prefab, Transform parent, int prewarm)
        {
            this.prefab = prefab;
            this.parent = parent;
            Prewarm(prewarm);
        }

        public T Get()
        {
            T view = TakeFree();
            view.gameObject.SetActive(true);
            return view;
        }

        public void Release(T view)
        {
            view.gameObject.SetActive(false);
            free.Push(view);
        }

        private T TakeFree()
        {
            if (free.Count > 0)
            {
                return free.Pop();
            }

            return Object.Instantiate(prefab, parent);
        }

        private void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                T view = Object.Instantiate(prefab, parent);
                Release(view);
            }
        }
    }
}
