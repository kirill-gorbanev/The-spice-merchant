using System.Collections.Generic;

namespace Code
{
    public interface IModeStat<T>
    {
        public T GetNewDataOption(T old);
    }

    public sealed class ParamList<T>
    {
        private readonly List<IModeStat<T>> datas = new();

        public ParamList()
        {
        }

        public ParamList(List<IModeStat<T>> datas)
        {
            this.datas = datas;
        }

        public void Add(IModeStat<T> v) => datas.Add(v);

        public void Remove(IModeStat<T> v) => datas.Remove(v);

        public T Use(T valueStart)
        {
            var i = valueStart;
            foreach (var use in datas)
                i = use.GetNewDataOption(i);
            return i;
        }
    }
}