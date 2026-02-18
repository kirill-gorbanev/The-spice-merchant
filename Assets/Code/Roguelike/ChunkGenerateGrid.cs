using System.Collections.Generic;
using UniRx;
using Unity.Mathematics;
using UnityEngine;

namespace Code.Roguelike
{
    public class ChunkGenerateGrid : MonoBehaviour
    {
        [SerializeField] private Transform player;

        [Space] [SerializeField] private int radiusView;
        [SerializeField] private float detectReload;
        [SerializeField] private Vector2 detectReloadMax2;
        [SerializeField] private Vector2 detectReloadMin2;

        [Space] [SerializeField] private Vector2 chunkSize;
        [SerializeField] private Vector2Int step;
        [SerializeField] private Vector2Int offsetChunkInit;
        [SerializeField] private float value = 2;

        private Vector2Int[] _activeChunks;
        private Vector2 _lastPosPlayer;
        private Vector2 _posMax;
        private Vector2 _posMin;

        public IReadOnlyCollection<Vector2Int> LoadChunks => _activeChunks;
        public ReactiveCommand OnGenerateCmd { get; } = new();
        public ReactiveCommand OnReloadCmd { get; } = new();

        public int SizeGrid => radiusView * radiusView;

        private void Awake()
        {
            _activeChunks = new Vector2Int[SizeGrid];
            _lastPosPlayer.y = -100;
        }

        private void Update()
        {
            Vector2 currentPos = player.position;

            float distanceMoved = Vector2.Distance(_lastPosPlayer, currentPos);
            bool isStationary = distanceMoved < detectReload;

            bool isOutsideHorizontal = currentPos.x < _posMin.x || currentPos.x > _posMax.x;
            bool isOutsideVertical = currentPos.y < _posMin.y || currentPos.y > _posMax.y;
            bool isOutsideBounds = isOutsideHorizontal || isOutsideVertical;

            if (isStationary || !isOutsideBounds)
                return;
            
            _lastPosPlayer = player.position;
            OnReloadCmd.Execute();
            Generate();
        }

        private void Generate()
        {
            var midH = (int)math.floor(radiusView / value);
            var midW = radiusView - midH;

            for (int i = -midH, k = 0; i < midH; i++)
            {
                for (int j = -midW; j < midW; j++, k++)
                {
                    if (k >= 0 && k < _activeChunks.Length)
                        _activeChunks[k] = new Vector2Int(
                            (int)math.floor(player.position.x / chunkSize.x) * step.x + i * step.x + offsetChunkInit.x,
                            (int)math.floor(player.position.y / chunkSize.y) * step.y + j * step.y + offsetChunkInit.y);
                }
            }

            _posMax = detectReloadMax2 + new Vector2(
                (int)math.floor(player.position.x / chunkSize.x) * step.x + (midH - 1) * step.x + offsetChunkInit.x,
                (int)math.floor(player.position.y / chunkSize.y) * step.y + (midW - 1) * step.y + offsetChunkInit.y);

            _posMin = detectReloadMin2 + new Vector2(
                (int)math.floor(player.position.x / chunkSize.x) * step.x - midH * step.x + offsetChunkInit.x,
                (int)math.floor(player.position.y / chunkSize.y) * step.y - midW * step.y + offsetChunkInit.y);

            OnGenerateCmd.Execute();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            var h = radiusView / 2;
            var w = radiusView / 2;
            for (int i = -h; i < h; i++)
            {
                for (int j = -w; j < w; j++)
                {
                    Gizmos.DrawCube(new Vector3((int)math.floor(player.position.x / chunkSize.x) * step.x + i * step.x,
                            (int)math.floor(player.position.y / chunkSize.y) * step.y + j * step.y),
                        new(chunkSize.x, chunkSize.y));
                }
            }

            Gizmos.color = Color.cyan;
            if (_activeChunks != null && _activeChunks.Length > 0)
                foreach (var a in _activeChunks)
                {
                    Gizmos.DrawCube(new Vector3(a.x, a.y), new(chunkSize.x, chunkSize.y));
                }


            Gizmos.color = Color.green;
            Gizmos.DrawSphere(_lastPosPlayer, detectReload);
            Gizmos.DrawLine(new(_posMax.x, _posMax.y), new(_posMin.x, _posMin.y));
            Gizmos.DrawLine(new(_posMax.x, _posMin.y), new(_posMin.x, _posMin.y));
            Gizmos.DrawLine(new(_posMin.x, _posMin.y), new(_posMin.x, _posMin.y));
            Gizmos.DrawLine(new(_posMin.x, _posMax.y), new(_posMin.x, _posMin.y));

            Gizmos.DrawLine(new(_posMax.x, _posMax.y), new(_posMax.x, _posMin.y));
            Gizmos.DrawLine(new(_posMax.x, _posMin.y), new(_posMax.x, _posMin.y));
            Gizmos.DrawLine(new(_posMin.x, _posMin.y), new(_posMax.x, _posMin.y));
            Gizmos.DrawLine(new(_posMin.x, _posMax.y), new(_posMax.x, _posMin.y));

            Gizmos.DrawLine(new(_posMax.x, _posMax.y), new(_posMin.x, _posMax.y));
            Gizmos.DrawLine(new(_posMax.x, _posMin.y), new(_posMin.x, _posMax.y));
            Gizmos.DrawLine(new(_posMin.x, _posMin.y), new(_posMin.x, _posMax.y));
            Gizmos.DrawLine(new(_posMin.x, _posMax.y), new(_posMin.x, _posMax.y));
        }
    }
}