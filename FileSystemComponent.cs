using System;
using System.Collections.Generic;

namespace FileSystem.Composite
{
    public abstract class FileSystemComponent
    {
        public string Name { get; protected set; }
        public abstract void Display(int depth);
        public abstract int GetSize();
    }

    //Лист
    public class File : FileSystemComponent
    {
        private int _size;
        public File(string name, int size) { Name = name; _size = size; }
        public override void Display(int depth) => Console.WriteLine(new string('-', depth) + " Файл: " + Name + " (" + _size + " KB)");
        public override int GetSize() => _size;
    }

    //Композит
    public class Directory : FileSystemComponent
    {
        private List<FileSystemComponent> _components = new List<FileSystemComponent>();

        public Directory(string name) { Name = name; }

        public void Add(FileSystemComponent component)
        {
            if (!_components.Contains(component)) _components.Add(component);
        }

        public void Remove(FileSystemComponent component) => _components.Remove(component);

        public override void Display(int depth)
        {
            Console.WriteLine(new string('-', depth) + " Папка: " + Name);
            foreach (var component in _components)
            {
                component.Display(depth + 2);
            }
        }

        public override int GetSize()
        {
            int totalSize = 0;
            foreach (var component in _components) totalSize += component.GetSize();
            return totalSize;
        }
    }
}